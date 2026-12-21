using Contracts.Models.Message;
using MessagingApi.Data;
using MessagingApi.Models;
using MessagingApi.Services;
using MessagingApi.Testing.Helper;
using Microsoft.EntityFrameworkCore;

namespace MessagingApi.UnitTests;

public sealed class ConversationServiceTests : IDisposable
{
    private const string CurrentUserId = TestUsers.CurrentUserId;
    private const string OtherUserId = TestUsers.OtherUserId;

    private readonly AppDbContext _dbContext;
    private readonly ConversationService _service;
    private readonly FakeHttpClientFactory _httpClientFactory;

    public ConversationServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);

        _httpClientFactory = new FakeHttpClientFactory();

        _service = new ConversationService(_dbContext, _httpClientFactory);
    }

    [Fact]
    public async Task CreateAsync_CreatesConversationWithBothParticipants()
    {
        var result = await _service.CreateAsync(CurrentUserId, new CreateConversationRequestDto
        {
            OtherUserId = OtherUserId,
            PetReportId = 42
        });

        Assert.NotNull(result);
        Assert.Equal(OtherUserId, result.OtherUserId);
        Assert.Equal("Other User", result.OtherUserName);
        Assert.Equal(42, result.PetReportId);

        var conversation = await _dbContext.Conversations
            .Include(item => item.Participants).SingleAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(2, conversation.Participants.Count);
        Assert.Contains(conversation.Participants, participant => participant.UserId == CurrentUserId);
        Assert.Contains(conversation.Participants, participant => participant.UserId == OtherUserId);
    }

    [Fact]
    public async Task CreateAsync_ReturnsExistingConversation_WhenPairAndPetAlreadyHaveOne()
    {
        var existingConversation = ConversationTestData.CreateConversation(CurrentUserId, OtherUserId, 42);
        _dbContext.Conversations.Add(existingConversation);
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var result = await _service.CreateAsync(CurrentUserId, new CreateConversationRequestDto
        {
            OtherUserId = OtherUserId,
            PetReportId = 42
        });

        Assert.NotNull(result);
        Assert.Equal(existingConversation.Id, result.Id);
        Assert.Single(await _dbContext.Conversations.ToListAsync(cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task CreateAsync_ReturnsNull_WhenRecipientDoesNotExist()
    {
        var result = await _service.CreateAsync(CurrentUserId, new CreateConversationRequestDto
        {
            OtherUserId = "missing-user",
            PetReportId = 42
        });

        Assert.Null(result);
        Assert.Empty(await _dbContext.Conversations.ToListAsync(cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task CreateAsync_Throws_WhenStartingConversationWithSelf()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(
            CurrentUserId,
            new CreateConversationRequestDto { OtherUserId = CurrentUserId, PetReportId = 42 }));
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenCallerIsNotParticipant()
    {
        var conversation = ConversationTestData.CreateConversation(CurrentUserId, OtherUserId, 42);
        _dbContext.Conversations.Add(conversation);
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var result = await _service.GetByIdAsync(conversation.Id, "outsider");

        Assert.Null(result);
    }

    [Fact]
    public async Task GetMyConversationsAsync_ReturnsOnlyCallerConversationsWithOtherUserDetails()
    {
        var conversation = ConversationTestData.CreateConversation(CurrentUserId, OtherUserId, 42);
        conversation.CreatedAt = DateTime.UtcNow;
        _dbContext.Conversations.Add(conversation);
        _dbContext.Conversations.Add(ConversationTestData.CreateConversation("another-user", "someone-else", 14));
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var result = await _service.GetMyConversationsAsync(CurrentUserId);

        var item = Assert.Single(result);
        Assert.Equal(conversation.Id, item.Id);
        Assert.Equal(OtherUserId, item.OtherUserId);
        Assert.Equal("Other User", item.OtherUserName);
    }

    [Fact]
    public async Task GetMyConversationsAsync_IncludesLastMessageAndUnreadCount()
    {
        var conversation = ConversationTestData.CreateConversation(CurrentUserId, OtherUserId, 42);
        var lastReadMessage = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = conversation.Id,
            SenderUserId = OtherUserId,
            Text = "Read message",
            CreatedAt = DateTime.UtcNow.AddMinutes(-2)
        };
        conversation.Participants.Single(p => p.UserId == CurrentUserId).LastReadMessageId = lastReadMessage.Id;
        _dbContext.Conversations.Add(conversation);
        _dbContext.Messages.AddRange(
            lastReadMessage,
            new Message
            {
                Id = Guid.NewGuid(),
                ConversationId = conversation.Id,
                SenderUserId = OtherUserId,
                Text = "Unread message",
                CreatedAt = DateTime.UtcNow.AddMinutes(-1)
            },
            new Message
            {
                Id = Guid.NewGuid(),
                ConversationId = conversation.Id,
                SenderUserId = CurrentUserId,
                Text = "My reply",
                CreatedAt = DateTime.UtcNow
            });
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var result = await _service.GetMyConversationsAsync(CurrentUserId);

        var item = Assert.Single(result);
        Assert.Equal("My reply", item.LastMessage);
        Assert.Equal(1, item.UnreadCount);
    }

    public void Dispose() => _dbContext.Dispose();
}
