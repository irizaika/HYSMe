
using Contracts.Models.Message;
using MessagingApi.Data;
using MessagingApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MessagingApi.Services;

public class MessagingService : IMessagingService
{
    private readonly AppDbContext _db;

    private const int MaxPageSize = 100;

    public MessagingService(AppDbContext db)
    {
        _db = db;
    }

    // --------------------------------------------------
    // GET MESSAGES
    // --------------------------------------------------

    public async Task<List<MessageDto>?> GetMessagesAsync(
        Guid conversationId,
        string currentUserId,
        int page,
        int pageSize)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currentUserId);

        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page));

        if (pageSize < 1 || pageSize > MaxPageSize)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        // Verify conversation access.
        if (!await IsParticipantAsync(conversationId, currentUserId))
            return null;

        return await GetMessagesPageAsync(
            conversationId,
            page,
            pageSize);
    }

    // --------------------------------------------------
    // MARK MESSAGES AS READ
    // --------------------------------------------------

    public async Task<bool> MarkAsReadAsync(
        Guid conversationId,
        string currentUserId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currentUserId);

        var participant = await _db.ConversationParticipants
            .FirstOrDefaultAsync(p =>
                p.ConversationId == conversationId &&
                p.UserId == currentUserId);

        if (participant is null)
            return false;

        // Get the latest message in the conversation.
        var lastMessageId = await _db.Messages
            .Where(m => m.ConversationId == conversationId)
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .Select(m => (Guid?)m.Id)
            .FirstOrDefaultAsync();

        participant.LastReadMessageId = lastMessageId;

        await _db.SaveChangesAsync();

        return true;
    }

    // --------------------------------------------------
    // PARTICIPANT VALIDATION
    // --------------------------------------------------

    private async Task<bool> IsParticipantAsync(
        Guid conversationId,
        string userId)
    {
        return await _db.ConversationParticipants
            .AnyAsync(p =>
                p.ConversationId == conversationId &&
                p.UserId == userId);
    }

    // --------------------------------------------------
    // MESSAGE PAGINATION
    // --------------------------------------------------

    private async Task<List<MessageDto>> GetMessagesPageAsync(
        Guid conversationId,
        int page,
        int pageSize)
    {
        return await _db.Messages
            .AsNoTracking()
            .Where(m => m.ConversationId == conversationId)

            // Get newest messages first for pagination.
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)

            .Skip((page - 1) * pageSize)
            .Take(pageSize)

            // Return selected messages in chronological order.
            .OrderBy(m => m.CreatedAt)
            .ThenBy(m => m.Id)

            .Select(m => new MessageDto
            {
                Id = m.Id,
                ConversationId = m.ConversationId,
                SenderUserId = m.SenderUserId,
                Text = m.Text,
                CreatedAt = m.CreatedAt
            })
            .ToListAsync();
    }
}
