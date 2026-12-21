using AuthApi.IntegrationTests.Helpers;
using Contracts.Models;
using System.Net;
using System.Net.Http.Json;

namespace AuthApi.IntegrationTests.ControllerTests;

public class AuthControllerLoginTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerLoginTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_ShouldReturnToken_WhenCredentialsAreValid()
    {
        var email = $"login-{Guid.NewGuid()}@test.com";
        const string password = "Password123!";

        var registerResponse = await IntegrationTestHelper.RegisterUserAsync(
            _client, email, password);

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            UserName = email,
            Password = password
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await IntegrationTestHelper.ReadResponseAsync<LoginResponseDto>(
            response);

        IntegrationTestHelper.AssertSuccess(content);

        Assert.NotNull(content!.Data);
        Assert.False(string.IsNullOrWhiteSpace(content.Data.Token));
    }

    [Fact]
    public async Task Login_WrongPassword_ShouldReturnUnauthorized()
    {
        var email = $"wrong-{Guid.NewGuid()}@test.com";

        var registerResponse = await IntegrationTestHelper.RegisterUserAsync(
            _client, email);

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            UserName = email,
            Password = "WrongPassword"
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var content = await IntegrationTestHelper.ReadResponseAsync<List<Error>>(
            response);

        IntegrationTestHelper.AssertFailure(content);

        Assert.Equal("Password", content!.Errors![0].Field);
    }

    [Fact]
    public async Task Login_UserDoesNotExist_ShouldReturnUnauthorized()
    {
        var email = $"missing-{Guid.NewGuid()}@test.com";

        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            UserName = email,
            Password = "Password123!"
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var content = await IntegrationTestHelper.ReadResponseAsync<List<Error>>(
            response);

        IntegrationTestHelper.AssertFailure(content);

        Assert.Equal("UserName", content!.Errors![0].Field);
    }
}
