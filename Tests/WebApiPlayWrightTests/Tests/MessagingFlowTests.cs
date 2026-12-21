using System.Text.RegularExpressions;
using Microsoft.Playwright;
using WebApiPlayWrightTests.Fixture;
using WebApiPlayWrightTests.Helpers;

namespace WebApiPlayWrightTests.Tests;

[TestFixture]
public class MessagingFlowTests : BasePageTest
{
    private string _aliceEmail = string.Empty;
    private string _bobEmail = string.Empty;

    [SetUp]
    public async Task SetUp()
    {
        _aliceEmail = $"pw-alice-{Guid.NewGuid():N}@example.com";
        _bobEmail = $"pw-bob-{Guid.NewGuid():N}@example.com";

        await CreatePlaywrightUserAsync(_aliceEmail);
        await CreatePlaywrightUserAsync(_bobEmail);
    }

    [TearDown]
    public async Task TearDown()
    {
        await ResetPlaywrightUserAsync(_aliceEmail);
        await ResetPlaywrightUserAsync(_bobEmail);
    }

    [Test]
    public async Task UserCanStartConversation()
    {
        await using var users = await LoginUsersAsync();
        var petId = await PetTestHelper.CreatePetReportAsync(users.AlicePage, "Alice's lost pet");

        await users.BobPage.GotoAsync($"/PetDetails/Index/{petId}");
        await users.BobPage.GetByRole(AriaRole.Button, new() { Name = "Message owner" }).ClickAsync();

        await Expect(users.BobPage.Locator("#sendMessageForm")).ToBeVisibleAsync();
        await Expect(users.BobPage.Locator(".card-header")).ToContainTextAsync(_aliceEmail);
    }

    [Test]
    public async Task UserCanSendMessage()
    {
        await using var users = await LoginUsersAsync();
        var conversationId = await StartConversationAsync(users.AlicePage, users.BobPage);

        await SendMessageAsync(users.BobPage, "Hello Alice");

        await Expect(users.BobPage.Locator("#conversationMessages").GetByText("Hello Alice", new() { Exact = true }))
            .ToBeVisibleAsync();
        Assert.That(conversationId, Is.Not.EqualTo(Guid.Empty));
    }

    [Test]
    public async Task OtherUserCanReceiveMessage()
    {
        await using var users = await LoginUsersAsync();
        await StartConversationAsync(users.AlicePage, users.BobPage);
        await SendMessageAsync(users.BobPage, "Message for Alice");

        await users.AlicePage.GotoAsync("/Conversations");
        await users.AlicePage.Locator(".list-group-item-action")
            .Filter(new() { HasText = _bobEmail })
            .ClickAsync();

        await Expect(users.AlicePage.Locator("#conversationMessages").GetByText("Message for Alice", new() { Exact = true }))
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task MessagesAreDisplayedInOrder()
    {
        await using var users = await LoginUsersAsync();
        await StartConversationAsync(users.AlicePage, users.BobPage);
        await SendMessageAsync(users.BobPage, "First message");
        await SendMessageAsync(users.BobPage, "Second message");
        await SendMessageAsync(users.BobPage, "Third message");

        var displayedMessages = await users.BobPage
             .Locator("#conversationMessages > div > div > div:first-child")
             .AllTextContentsAsync();

        Assert.That(displayedMessages, Is.EqualTo(new[]
        {
            "First message",
            "Second message",
            "Third message"
        }));
    }

    [Test]
    public async Task UnreadCountUpdates()
    {
        await using var users = await LoginUsersAsync();
        await StartConversationAsync(users.AlicePage, users.BobPage);
        await SendMessageAsync(users.BobPage, "Unread message");

        await users.AlicePage.GotoAsync("/Conversations");
        var conversation = users.AlicePage.Locator(".list-group-item-action")
            .Filter(new() { HasText = _bobEmail });
        await Expect(conversation.Locator(".badge")).ToHaveTextAsync("1");

        await conversation.ClickAsync();
        await users.AlicePage.GotoAsync("/Conversations");

        await Expect(users.AlicePage.Locator(".list-group-item-action")
            .Filter(new() { HasText = _bobEmail })
            .Locator(".badge")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task UserCannotAccessOtherConversation()
    {
        await using var users = await LoginUsersAsync();
        var outsiderEmail = $"pw-owner-{Guid.NewGuid():N}@example.com";
        await CreatePlaywrightUserAsync(outsiderEmail);

        try
        {
            await using var ownerContext = await Browser.NewContextAsync(new BrowserNewContextOptions
            {
                BaseURL = BaseUrl
            });
            var ownerPage = await ownerContext.NewPageAsync();
            await new PlaywrightTestUser(outsiderEmail).LoginAsync(ownerPage);
            var petId = await PetTestHelper.CreatePetReportAsync(ownerPage, "Private conversation pet");

            await users.BobPage.GotoAsync($"/PetDetails/Index/{petId}");
            await users.BobPage.GetByRole(AriaRole.Button, new() { Name = "Message owner" }).ClickAsync();
            var conversationId = await GetConversationIdAsync(users.BobPage);

            await users.AlicePage.GotoAsync($"/Conversations?conversationId={conversationId}");

            await Expect(users.AlicePage.GetByRole(AriaRole.Alert))
                .ToContainTextAsync("Conversation not found.");
            await Expect(users.AlicePage.Locator("#sendMessageForm")).ToHaveCountAsync(0);
        }
        finally
        {
            await ResetPlaywrightUserAsync(outsiderEmail);
        }
    }

    private Task CreatePlaywrightUserAsync(string email) => new PlaywrightTestUser(email).CreateAsync();

    private Task ResetPlaywrightUserAsync(string email) => new PlaywrightTestUser(email).ResetAsync();

    private Task<UsersLoginSession> LoginUsersAsync() =>
        UserLoginHelper.LoginAsync(Browser, _aliceEmail, _bobEmail, BaseUrl);


    private async Task<Guid> StartConversationAsync(IPage ownerPage, IPage senderPage)
    {
        var petId = await PetTestHelper.CreatePetReportAsync(ownerPage, "Alice messaging pet");
        await senderPage.GotoAsync($"/PetDetails/Index/{petId}");
        await senderPage.GetByRole(AriaRole.Button, new() { Name = "Message owner" }).ClickAsync();
        return await GetConversationIdAsync(senderPage);
    }

    private async Task<Guid> GetConversationIdAsync(IPage page)
    {
        var form = page.Locator("#sendMessageForm");
        await Expect(form).ToBeVisibleAsync();
        var conversationId = await form.GetAttributeAsync("data-conversation-id");
        Assert.That(conversationId, Is.Not.Null.And.Not.Empty);
        return Guid.Parse(conversationId!);
    }

    private async Task SendMessageAsync(IPage page, string text)
    {
        await page.FillAsync("#messageText", text);
        await page.GetByRole(AriaRole.Button, new() { Name = "Send" }).ClickAsync();
        await Expect(page.Locator("#conversationMessages").GetByText(text, new() { Exact = true }))
            .ToBeVisibleAsync();
    }
}
