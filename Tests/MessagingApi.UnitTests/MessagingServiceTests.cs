using MessagingApi.Data;
using MessagingApi.Models;
using MessagingApi.Services;
using MessagingApi.Testing.Helper;
using Microsoft.EntityFrameworkCore;

namespace MessagingApi.UnitTests;

public sealed class MessagingServiceTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly MessagingService _service;

    public MessagingServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _service = new MessagingService(_dbContext);
    }

    [Fact]
    public async Task GetMessagesAsync_ReturnsNull_WhenUserIsNotParticipant()
    {
        var conversationId = Guid.NewGuid();
        _dbContext.Messages.Add(ConversationTestData.CreateMessage(
            conversationId,
            "participant",
            "Private message"));
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var result = await _service.GetMessagesAsync(conversationId, "outsider", 1, 30);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetMessagesAsync_ReturnsRequestedPageInChronologicalOrder()
    {
        var conversationId = Guid.NewGuid();
        _dbContext.ConversationParticipants.Add(new ConversationParticipant
        {
            ConversationId = conversationId,
            UserId = "reader"
        });

        var expectedMessages = Enumerable.Range(1, 3)
            .Select(index => ConversationTestData.CreateMessage(
                conversationId,
                "sender",
                $"Message {index}",
                DateTime.UtcNow.AddMinutes(index)))
            .ToList();
        _dbContext.Messages.AddRange(expectedMessages);
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var result = await _service.GetMessagesAsync(conversationId, "reader", page: 1, pageSize: 2);

        Assert.NotNull(result);
        Assert.Equal(["Message 2", "Message 3"], result.Select(message => message.Text));
    }

    [Theory]
    [InlineData(0, 30)]
    [InlineData(1, 101)]
    public async Task GetMessagesAsync_Throws_WhenPaginationIsOutOfRange(int page, int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _service.GetMessagesAsync(Guid.NewGuid(), "reader", page, pageSize));
    }

    [Fact]
    public async Task SendMessageAsync_TrimsAndPersistsMessage_WhenUserIsParticipant()
    {
        var conversationId = Guid.NewGuid();
        _dbContext.ConversationParticipants.Add(new ConversationParticipant
        {
            ConversationId = conversationId,
            UserId = "sender"
        });
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var result = await _service.SendMessageAsync(conversationId, "sender", "  Hello there  ");

        Assert.NotNull(result);
        Assert.Equal(conversationId, result.ConversationId);
        Assert.Equal("sender", result.SenderUserId);
        Assert.Equal("Hello there", result.Text);

        var savedMessage = await _dbContext.Messages.SingleAsync(cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(result.Id, savedMessage.Id);
        Assert.Equal("Hello there", savedMessage.Text);
    }

    [Fact]
    public async Task SendMessageAsync_ReturnsNull_WhenUserIsNotParticipant()
    {
        var result = await _service.SendMessageAsync(Guid.NewGuid(), "outsider", "Hello");

        Assert.Null(result);
        Assert.Empty(await _dbContext.Messages.ToListAsync(cancellationToken: TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("\t\r\n")]
    public async Task SendMessageAsync_Throws_WhenTextIsBlank(string text)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SendMessageAsync(Guid.NewGuid(), "sender", text));
    }

    [Fact]
    public async Task SendMessageAsync_Throws_WhenTextExceedsLimit()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _service.SendMessageAsync(Guid.NewGuid(), "sender", new string('x', 2001)));
    }

    [Fact]
    public async Task MarkAsReadAsync_UpdatesParticipantToLatestMessage()
    {
        var conversationId = Guid.NewGuid();
        var participant = new ConversationParticipant
        {
            ConversationId = conversationId,
            UserId = "reader"
        };
        var olderMessage = ConversationTestData.CreateMessage(
            conversationId,
            "sender",
            "Older",
            DateTime.UtcNow.AddMinutes(-1));
        var latestMessage = ConversationTestData.CreateMessage(
            conversationId,
            "sender",
            "Latest",
            DateTime.UtcNow);
        _dbContext.ConversationParticipants.Add(participant);
        _dbContext.Messages.AddRange(olderMessage, latestMessage);
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var result = await _service.MarkAsReadAsync(conversationId, "reader");

        Assert.True(result);
        Assert.Equal(latestMessage.Id, participant.LastReadMessageId);
    }

    [Fact]
    public async Task MarkAsReadAsync_ReturnsFalse_WhenUserIsNotParticipant()
    {
        var result = await _service.MarkAsReadAsync(Guid.NewGuid(), "outsider");

        Assert.False(result);
    }

    public void Dispose() => _dbContext.Dispose();
}
