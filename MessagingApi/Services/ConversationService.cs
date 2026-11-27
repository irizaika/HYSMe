
using System.Net;
using System.Net.Http.Json;
using Contracts.Models;
using Contracts.Models.Message;
using MessagingApi.Data;
using MessagingApi.Models;
using MessagingApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MessagingApi.Services;

public class ConversationService : IConversationService
{
    private readonly AppDbContext _db;
    private readonly IHttpClientFactory _httpClientFactory;

    public ConversationService(
        AppDbContext db,
        IHttpClientFactory httpClientFactory)
    {
        _db = db;
        _httpClientFactory = httpClientFactory;
    }

    // --------------------------------------------------
    // CREATE CONVERSATION
    // --------------------------------------------------

    public async Task<ConversationDto?> CreateAsync(
        string currentUserId,
        CreateConversationRequestDto request)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currentUserId);
        ArgumentNullException.ThrowIfNull(request);

        var otherUserId = request.OtherUserId?.Trim();

        ArgumentException.ThrowIfNullOrWhiteSpace(otherUserId);

        if (currentUserId == otherUserId)
            throw new ArgumentException(
                "A conversation cannot be created with yourself.");

        var petReportId = ParsePetReportId(request.PetReportId);

        // Verify that both users exist in AuthApi.
        var users = await Task.WhenAll(
            GetUserAsync(currentUserId),
            GetUserAsync(otherUserId));

        var currentUser = users[0];
        var otherUser = users[1];

        if (currentUser is null || otherUser is null)
            return null;

        // Check whether this conversation already exists.
        var existingConversation = await FindExistingConversationAsync(
            currentUserId,
            otherUserId,
            petReportId);

        if (existingConversation is not null)
        {
            return await MapToDtoAsync(
                existingConversation,
                currentUserId,
                otherUser);
        }

        // Create a new conversation.
        var now = DateTime.UtcNow;

        var conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            PetReportId = petReportId,
            CreatedAt = now,

            Participants =
            [
                new ConversationParticipant
                {
                    UserId = currentUserId,
                    JoinedAt = now
                },
                new ConversationParticipant
                {
                    UserId = otherUserId,
                    JoinedAt = now
                }
            ]
        };

        _db.Conversations.Add(conversation);

        await _db.SaveChangesAsync();

        return await MapToDtoAsync(
            conversation,
            currentUserId,
            otherUser);
    }

    // --------------------------------------------------
    // GET CONVERSATION BY ID
    // --------------------------------------------------

    public async Task<ConversationDto?> GetByIdAsync(
        Guid conversationId,
        string currentUserId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currentUserId);

        var conversation = await _db.Conversations
            .AsNoTracking()
            .Include(c => c.Participants)
            .FirstOrDefaultAsync(c => c.Id == conversationId);

        if (conversation is null || !IsParticipant(conversation, currentUserId))
            return null;

        var otherUserId = GetOtherUserId(conversation, currentUserId);
        var otherUser = await GetUserAsync(otherUserId);

        return await MapToDtoAsync(
            conversation,
            currentUserId,
            otherUser);
    }

    // --------------------------------------------------
    // GET ALL USER CONVERSATIONS
    // --------------------------------------------------

    public async Task<List<ConversationDto>> GetMyConversationsAsync(
        string currentUserId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currentUserId);

        var conversations = await _db.Conversations
            .AsNoTracking()
            .Include(c => c.Participants)
            .Where(c => c.Participants.Any(
                p => p.UserId == currentUserId))
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        if (conversations.Count == 0)
            return [];

        // Get all other participant IDs.
        var otherUserIds = conversations
            .Select(c => GetOtherUserId(c, currentUserId))
            .Where(id => !string.IsNullOrEmpty(id))
            .Distinct()
            .ToList();

        // Retrieve user profiles in parallel.
        var users = await Task.WhenAll(
            otherUserIds.Select(GetUserAsync));

        var usersById = otherUserIds
            .Select((id, index) => new
            {
                UserId = id,
                User = users[index]
            })
            .ToDictionary(x => x.UserId, x => x.User);

        // Build conversation DTOs.
        var result = new List<ConversationDto>();

        foreach (var conversation in conversations)
        {
            var otherUserId = GetOtherUserId(
                conversation,
                currentUserId);

            usersById.TryGetValue(otherUserId, out var otherUser);

            var dto = await MapToDtoAsync(
                conversation,
                currentUserId,
                otherUser);

            result.Add(dto);
        }

        return result;
    }

    // --------------------------------------------------
    // FIND EXISTING CONVERSATION
    // --------------------------------------------------

    private async Task<Conversation?> FindExistingConversationAsync(
        string currentUserId,
        string otherUserId,
        Guid? petReportId)
    {
        return await _db.Conversations
            .Include(c => c.Participants)
            .FirstOrDefaultAsync(c =>
                c.PetReportId == petReportId &&
                c.Participants.Count == 2 &&
                c.Participants.Any(p => p.UserId == currentUserId) &&
                c.Participants.Any(p => p.UserId == otherUserId));
    }

    // --------------------------------------------------
    // MAP CONVERSATION TO DTO
    // --------------------------------------------------

    private async Task<ConversationDto> MapToDtoAsync(
        Conversation conversation,
        string currentUserId,
        UserSummaryDto? otherUser)
    {
        var otherUserId = GetOtherUserId(
            conversation,
            currentUserId);

        var participant = conversation.Participants
            .Single(p => p.UserId == currentUserId);

        var lastMessage = await GetLastMessageAsync(conversation.Id);

        var unreadCount = await GetUnreadCountAsync(
            conversation.Id,
            currentUserId,
            participant.LastReadMessageId);

        return new ConversationDto
        {
            Id = conversation.Id,
            OtherUserId = otherUserId,
            OtherUserName = otherUser?.Name ?? otherUserId,
            PetReportId = conversation.PetReportId?.ToString(),
            LastMessage = lastMessage,
            CreatedAt = conversation.CreatedAt,
            UnreadCount = unreadCount
        };
    }

    // --------------------------------------------------
    // MESSAGE HELPERS
    // --------------------------------------------------

    private async Task<string?> GetLastMessageAsync(Guid conversationId)
    {
        return await _db.Messages
            .AsNoTracking()
            .Where(m => m.ConversationId == conversationId)
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => m.Text)
            .FirstOrDefaultAsync();
    }

    private async Task<int> GetUnreadCountAsync(
        Guid conversationId,
        string currentUserId,
        Guid? lastReadMessageId)
    {
        var messages = _db.Messages
            .AsNoTracking()
            .Where(m =>
                m.ConversationId == conversationId &&
                m.SenderUserId != currentUserId);

        if (lastReadMessageId.HasValue)
        {
            var lastReadAt = await _db.Messages
                .Where(m =>
                    m.Id == lastReadMessageId.Value &&
                    m.ConversationId == conversationId)
                .Select(m => (DateTime?)m.CreatedAt)
                .FirstOrDefaultAsync();

            if (lastReadAt.HasValue)
            {
                messages = messages.Where(
                    m => m.CreatedAt > lastReadAt.Value);
            }
        }

        return await messages.CountAsync();
    }

    // --------------------------------------------------
    // AUTH API
    // --------------------------------------------------

    private async Task<UserSummaryDto?> GetUserAsync(string userId)
    {
        var client = _httpClientFactory.CreateClient("AuthApi");

        using var response = await client.GetAsync(
            $"api/auth/users/{Uri.EscapeDataString(userId)}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<UserSummaryDto>()
            ?? throw new InvalidDataException(
                "AuthApi returned an empty user profile.");
    }

    // --------------------------------------------------
    // GENERAL HELPERS
    // --------------------------------------------------

    private static Guid? ParsePetReportId(string? petReportId)
    {
        if (string.IsNullOrWhiteSpace(petReportId))
            return null;

        if (!Guid.TryParse(petReportId, out var id))
            throw new ArgumentException(
                "PetReportId must be a valid GUID.");

        return id;
    }

    private static bool IsParticipant(
        Conversation conversation,
        string userId)
    {
        return conversation.Participants.Any(
            p => p.UserId == userId);
    }

    private static string GetOtherUserId(
        Conversation conversation,
        string currentUserId)
    {
        return conversation.Participants
            .Single(p => p.UserId != currentUserId)
            .UserId;
    }
}
