using AuthApi.IntegrationTests.Helpers;
using AuthApi.Models;
using Contracts.Enums;
using Contracts.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace AuthApi.IntegrationTests.ControllerTests;

public class AuthControllerAssignRoleTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    private const string TestPassword = "Password123!";

    public AuthControllerAssignRoleTests(
        CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task AssignRole_ShouldReturnOk()
    {
        var email = $"user-{Guid.NewGuid():N}@test.com";

        await RegisterUserAsync(email);

        var token = await CreateAdminAndGetTokenAsync();

        var response = await SendAssignRoleAsync(
            email, Role.RoleAdmin, token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await IntegrationTestHelper
            .ReadResponseAsync<string>(response);

        IntegrationTestHelper.AssertSuccess(content, "Role assigned");

        var roles = await GetUserRolesAsync(email);

        Assert.Contains(Role.RoleUser, roles);
        Assert.Contains(Role.RoleAdmin, roles);
    }

    [Fact]
    public async Task AssignRole_EmptyEmail_ShouldReturnBadRequest()
    {
        var token = await CreateAdminAndGetTokenAsync();

        var response = await SendAssignRoleAsync(
            "", Role.RoleAdmin, token);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AssignRole_EmptyRole_ShouldReturnBadRequest()
    {
        var token = await CreateAdminAndGetTokenAsync();

        var response = await SendAssignRoleAsync(
            "user@test.com", "", token);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AssignRole_NullEmail_ShouldReturnBadRequest()
    {
        var token = await CreateAdminAndGetTokenAsync();

        var response = await SendAssignRoleAsync(
            null, Role.RoleAdmin, token);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AssignRole_UserNotFound_ShouldReturnNotFound()
    {
        var token = await CreateAdminAndGetTokenAsync();

        var response = await SendAssignRoleAsync(
            $"missing-{Guid.NewGuid():N}@test.com",
            Role.RoleAdmin,
            token);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task AssignRole_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        var response = await SendAssignRoleAsync(
            "user@test.com", Role.RoleAdmin);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AssignRole_AsNormalUser_ShouldReturnForbidden()
    {
        var email = $"normal-{Guid.NewGuid():N}@test.com";

        await RegisterUserAsync(email);

        var token = await LoginAndGetTokenAsync(email);

        var response = await SendAssignRoleAsync(
            email, Role.RoleAdmin, token);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        var roles = await GetUserRolesAsync(email);

        Assert.Contains(Role.RoleUser, roles);
        Assert.DoesNotContain(Role.RoleAdmin, roles);
    }

    [Fact]
    public async Task AssignRole_AlreadyAssignedRole_ShouldReturnOk()
    {
        var email = $"user-{Guid.NewGuid():N}@test.com";

        await RegisterUserAsync(email);

        var token = await CreateAdminAndGetTokenAsync();

        var response = await SendAssignRoleAsync(
            email, Role.RoleUser, token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var roles = await GetUserRolesAsync(email);

        Assert.Single(roles.Where(r => r == Role.RoleUser));
    }

    // ---------------- ROLE-SPECIFIC HELPERS ----------------

    private async Task RegisterUserAsync(string email)
    {
        var response = await IntegrationTestHelper.RegisterUserAsync(
            _client, email, TestPassword);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task<string> CreateAdminAndGetTokenAsync()
    {
        var email = $"admin-{Guid.NewGuid():N}@test.com";

        using var scope = _factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            Name = "Test Admin"
        };

        var createResult = await userManager.CreateAsync(
            admin, TestPassword);

        Assert.True(
            createResult.Succeeded,
            string.Join(", ", createResult.Errors.Select(e => e.Description)));

        var roleResult = await userManager.AddToRoleAsync(
            admin, Role.RoleAdmin);

        Assert.True(
            roleResult.Succeeded,
            string.Join(", ", roleResult.Errors.Select(e => e.Description)));

        return await LoginAndGetTokenAsync(email);
    }

    private async Task<string> LoginAndGetTokenAsync(string email)
    {
        var response = await IntegrationTestHelper.PostAsync(
            _client,
            "/api/auth/login",
            new
            {
                UserName = email,
                Password = TestPassword
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await IntegrationTestHelper
            .ReadResponseAsync<LoginResponseDto>(response);

        IntegrationTestHelper.AssertSuccess(content);

        Assert.NotNull(content!.Data);
        Assert.False(string.IsNullOrWhiteSpace(content.Data.Token));

        return content.Data.Token;
    }

    private async Task<HttpResponseMessage> SendAssignRoleAsync(
        string? email,
        string? role,
        string? token = null)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/auth/assign-role")
        {
            Content = JsonContent.Create(new
            {
                Email = email,
                Role = role
            })
        };

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return await _client.SendAsync(
            request,
            TestContext.Current.CancellationToken);
    }

    private async Task<List<string>> GetUserRolesAsync(string email)
    {
        using var scope = _factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var user = await userManager.FindByEmailAsync(email);

        Assert.NotNull(user);

        var roles = await userManager.GetRolesAsync(user);

        return roles.ToList();
    }
}
