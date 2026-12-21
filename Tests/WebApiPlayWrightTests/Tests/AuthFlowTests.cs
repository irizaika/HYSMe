using Microsoft.Playwright;
using WebApiPlayWrightTests.Fixture;

namespace WebApiPlayWrightTests.Tests;

[TestFixture]
public class AuthFlowTests : BasePageTest
{
    private static string AuthApiBaseUrl =>
        Environment.GetEnvironmentVariable("AUTH_API") ?? "https://localhost:7000";
    private string _email = string.Empty;

    [SetUp]
    public async Task CleanPlaywrightUserBeforeTest()
    {
        _email = $"pw-{Guid.NewGuid():N}@example.com";
        await ResetPlaywrightUserAsync(_email);
    }

    [TearDown]
    public Task CleanPlaywrightUserAfterTest() => ResetPlaywrightUserAsync(_email);

    [Test]
    public async Task UserCanRegisterLoginAndLogout()
    {
        var email = _email;
        const string password = "Password123!";
        const string phone = "12345667890";

        await Page.GotoAsync("/Auth/Register");
        await Page.FillAsync("#Email", email);
        await Page.FillAsync("#Name", "Playwright Test User");
        await Page.FillAsync("#Password", password);
        await Page.FillAsync("#PhoneNumber", phone);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Register" }).ClickAsync();

        await Expect(Page).ToHaveURLAsync(new Regex(".*/$"));
        await Expect(Page.Locator(".dropdown-toggle")).ToContainTextAsync(email);

        await Page.Locator(".dropdown-toggle").ClickAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "Logout" }).ClickAsync();
        await Expect(Page.Locator(".dropdown-toggle")).ToHaveCountAsync(0);

        await Page.GotoAsync("/Auth/Login");
        await Page.FillAsync("#UserName", email);
        await Page.FillAsync("#Password", password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();

        await Expect(Page).ToHaveURLAsync(new Regex(".*/$"));
        await Expect(Page.Locator(".dropdown-toggle")).ToContainTextAsync(email);

        await Page.Locator(".dropdown-toggle").ClickAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "Logout" }).ClickAsync();
        await Expect(Page.Locator(".dropdown-toggle")).ToHaveCountAsync(0);
    }

    private static async Task ResetPlaywrightUserAsync(string email)
    {
        using var client = new HttpClient { BaseAddress = new Uri(AuthApiBaseUrl) };
        var path = $"/test/reset-playwright-user?email={Uri.EscapeDataString(email)}";
        using var response = await client.PostAsync(path, null);
        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.That(
            response.IsSuccessStatusCode,
            Is.True,
            $"Could not clean Playwright test users: {response.StatusCode} {responseBody}");
    }
}
