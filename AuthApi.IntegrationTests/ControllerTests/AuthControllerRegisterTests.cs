using AuthApi.Data;
using AuthApi.IntegrationTests.Helpers;
using AuthApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace AuthApi.IntegrationTests.ControllerTests;

public class AuthControllerRegisterTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public AuthControllerRegisterTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _factory = factory;
    }

    [Fact]
    public async Task Register_ShouldReturnSuccess()
    {
        var email = $"register-{Guid.NewGuid()}@test.com";

        var response = await IntegrationTestHelper.RegisterUserAsync(
            _client, email);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await IntegrationTestHelper.ReadResponseAsync<object>(response);

        IntegrationTestHelper.AssertSuccess(
            content, "User registered successfully");
    }

    [Fact]
    public async Task Register_EmailExists_ShouldReturnBadRequest()
    {
        var email = $"exists-{Guid.NewGuid()}@test.com";

        using (var scope = _factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var result = await userManager.CreateAsync(
                new ApplicationUser
                {
                    Email = email,
                    UserName = email,
                    Name = "Existing User"
                },
                "Password123!");

            Assert.True(result.Succeeded);
        }

        var response = await IntegrationTestHelper.RegisterUserAsync(
            _client, email);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var content = await IntegrationTestHelper.ReadResponseAsync<object>(response);

        IntegrationTestHelper.AssertFailure(content);
    }

    [Fact]
    public async Task Register_NameExists_ShouldAllowDifferentEmail()
    {
        var existingEmail = $"existing-{Guid.NewGuid()}@test.com";
        var newEmail = $"new-{Guid.NewGuid()}@test.com";

        using (var scope = _factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var result = await userManager.CreateAsync(
                new ApplicationUser
                {
                    Email = existingEmail,
                    UserName = existingEmail,
                    Name = "Test User"
                },
                "Password123!");

            Assert.True(result.Succeeded);
        }

        var response = await IntegrationTestHelper.RegisterUserAsync(
            _client, newEmail, name: "Test User");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await IntegrationTestHelper.ReadResponseAsync<object>(response);

        IntegrationTestHelper.AssertSuccess(
            content, "User registered successfully");
    }

    [Fact]
    public async Task Register_InvalidPassword_ShouldReturnError()
    {
        var email = $"invalid-{Guid.NewGuid()}@test.com";

        var response = await IntegrationTestHelper.RegisterUserAsync(
            _client, email, password: "123");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var content = await IntegrationTestHelper.ReadResponseAsync<object>(response);

        IntegrationTestHelper.AssertFailure(content);

        Assert.Contains(content!.Errors!, e => e.Field == "Password");
    }

    [Fact]
    public async Task Register_MissingEmail_ShouldReturnError()
    {
        var response = await IntegrationTestHelper.RegisterUserAsync(
            _client, "", name: "Test");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var content = await IntegrationTestHelper.ReadResponseAsync<object>(response);

        IntegrationTestHelper.AssertFailure(content);

        Assert.Contains(content!.Errors!, e => e.Field == "Email");
    }

    [Fact]
    public async Task Register_ShouldPersistUserInDatabase()
    {
        var email = $"persist-{Guid.NewGuid()}@test.com";

        var response = await IntegrationTestHelper.RegisterUserAsync(
            _client, email, name: "Persist User");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var scope = _factory.Services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var user = db.ApplicationUsers
            .FirstOrDefault(u => u.Email == email);

        Assert.NotNull(user);
        Assert.Equal("Persist User", user.Name);
    }

    [Fact]
    public async Task Register_ShouldBeCaseInsensitive_ForEmail()
    {
        var email = $"case-{Guid.NewGuid()}@test.com";

        var firstResponse = await IntegrationTestHelper.RegisterUserAsync(
            _client, email);

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);

        var secondResponse = await IntegrationTestHelper.RegisterUserAsync(
            _client, email.ToUpperInvariant());

        Assert.Equal(HttpStatusCode.BadRequest, secondResponse.StatusCode);

        var content = await IntegrationTestHelper.ReadResponseAsync<object>(
            secondResponse);

        IntegrationTestHelper.AssertFailure(content);

        Assert.Contains(content!.Errors!, e => e.Field == "Email");
    }
}
