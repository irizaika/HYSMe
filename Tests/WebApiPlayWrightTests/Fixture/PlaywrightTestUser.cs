using System.Net.Http.Json;
using Microsoft.Playwright;

namespace WebApiPlayWrightTests.Fixture;

public sealed class PlaywrightTestUser
{
    public const string Password = "Password123!";

    private static string AuthApiBaseUrl =>
        Environment.GetEnvironmentVariable("AUTH_API") ?? "https://localhost:7000";

    public PlaywrightTestUser(string email)
    {
        Email = email;
    }

    public string Email { get; }

    public async Task CreateAsync()
    {
        using var client = new HttpClient { BaseAddress = new Uri(AuthApiBaseUrl) };
        using var response = await client.PostAsJsonAsync("/api/auth/register",
            new
            {
                Email,
                Name = Email,
                PhoneNumber = "12345667890",
                Password
            });
        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.That(
            response.IsSuccessStatusCode,
            Is.True,
            $"Could not create Playwright test user {Email}: {response.StatusCode} {responseBody}");
    }

    public async Task ResetAsync()
    {
        if (string.IsNullOrWhiteSpace(Email))
        {
            return;
        }

        using var client = new HttpClient { BaseAddress = new Uri(AuthApiBaseUrl) };
        var path = $"/test/reset-playwright-user?email={Uri.EscapeDataString(Email)}";
        using var response = await client.PostAsync(path, null);
        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.That(
            response.IsSuccessStatusCode,
            Is.True,
            $"Could not clean Playwright test user {Email}: {response.StatusCode} {responseBody}");
    }

    public async Task LoginAsync(IPage page)
    {
        await page.GotoAsync("/Auth/Login");
        await page.FillAsync("#UserName", Email);
        await page.FillAsync("#Password", Password);
        await page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();

        var userMenu = page.Locator(".dropdown-toggle");
        await userMenu.WaitForAsync();
        Assert.That(await userMenu.TextContentAsync(), Does.Contain(Email));
    }
}
