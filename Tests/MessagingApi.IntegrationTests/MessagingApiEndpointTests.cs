using System.Net;
using System.Net.Http.Json;
using Contracts.Models;
using Contracts.Models.Message;
using MessagingApi.Testing.Helper;

namespace MessagingApi.IntegrationTests;

public sealed class MessagingApiEndpointTests
{
    [Fact]
    public async Task ProtectedEndpoints_RequireAuthentication()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(
            "/api/conversations",
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ConversationCanBeCreated_MessagedAndMarkedAsRead()
    {
        using var factory = new CustomWebApplicationFactory();
        using var alice = factory.CreateAuthenticatedClient(TestUsers.AliceId);
        using var bob = factory.CreateAuthenticatedClient(TestUsers.BobId);

        var createResponse = await alice.PostAsJsonAsync(
            "/api/conversations",
            new CreateConversationRequestDto
            {
                OtherUserId = TestUsers.BobId,
                PetReportId = 42
            },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, createResponse.StatusCode);
        var createResult = await ReadResponseAsync<ConversationDto>(createResponse);
        Assert.True(createResult.IsSuccess);
        Assert.NotNull(createResult.Data);
        Assert.Equal(TestUsers.BobId, createResult.Data.OtherUserId);
        Assert.Equal("Bob", createResult.Data.OtherUserName);

        var conversationId = createResult.Data.Id;
        var sendResponse = await bob.PostAsJsonAsync(
            $"/api/conversations/{conversationId}/messages",
            new CreateMessageRequestDto { Text = "Hello Alice" },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, sendResponse.StatusCode);
        var sendResult = await ReadResponseAsync<MessageDto>(sendResponse);
        Assert.True(sendResult.IsSuccess);
        Assert.NotNull(sendResult.Data);
        Assert.Equal(TestUsers.BobId, sendResult.Data.SenderUserId);
        Assert.Equal("Hello Alice", sendResult.Data.Text);

        var messagesResponse = await alice.GetAsync(
            $"/api/conversations/{conversationId}/messages",
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, messagesResponse.StatusCode);
        var messagesResult = await ReadResponseAsync<List<MessageDto>>(messagesResponse);
        Assert.True(messagesResult.IsSuccess);
        var message = Assert.Single(messagesResult.Data!);
        Assert.Equal("Hello Alice", message.Text);
        Assert.Equal(TestUsers.BobId, message.SenderUserId);

        var markReadResponse = await alice.PutAsync(
            $"/api/conversations/{conversationId}/messages/read",
            content: null,
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, markReadResponse.StatusCode);

        var conversationsResponse = await alice.GetAsync(
            "/api/conversations",
            TestContext.Current.CancellationToken);
        var conversationsResult = await ReadResponseAsync<List<ConversationDto>>(conversationsResponse);
        Assert.True(conversationsResult.IsSuccess);
        var conversation = Assert.Single(conversationsResult.Data!);
        Assert.Equal(conversationId, conversation.Id);
        Assert.Equal("Hello Alice", conversation.LastMessage);
        Assert.Equal(0, conversation.UnreadCount);
    }

    [Fact]
    public async Task ConversationMessages_AreNotAvailableToNonParticipants()
    {
        using var factory = new CustomWebApplicationFactory();
        using var alice = factory.CreateAuthenticatedClient(TestUsers.AliceId);
        using var bob = factory.CreateAuthenticatedClient(TestUsers.BobId);
        using var outsider = factory.CreateAuthenticatedClient("outsider");

        var createResponse = await alice.PostAsJsonAsync(
            "/api/conversations",
            new CreateConversationRequestDto
            {
                OtherUserId = TestUsers.BobId,
                PetReportId = 91
            },
            TestContext.Current.CancellationToken);
        var createResult = await ReadResponseAsync<ConversationDto>(createResponse);
        Assert.NotNull(createResult.Data);

        var sendResponse = await bob.PostAsJsonAsync(
            $"/api/conversations/{createResult.Data.Id}/messages",
            new CreateMessageRequestDto { Text = "Private message" },
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, sendResponse.StatusCode);

        var response = await outsider.GetAsync(
            $"/api/conversations/{createResult.Data.Id}/messages",
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static async Task<ApiResponse<T>> ReadResponseAsync<T>(HttpResponseMessage response)
    {
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.NotNull(result);
        return result;
    }
}
