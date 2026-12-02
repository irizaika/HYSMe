using Contracts.Models;
using System.Net;
using System.Net.Http.Json;

namespace AuthApi.IntegrationTests.Helpers;

public static class IntegrationTestHelper
{
    public static async Task<HttpResponseMessage> RegisterUserAsync(
        HttpClient client,
        string email,
        string password = "Password123!",
        string name = "Test User")
    {
        return await client.PostAsJsonAsync("/api/auth/register", new
        {
            Email = email,
            Password = password,
            Name = name
        }, cancellationToken: TestContext.Current.CancellationToken);
    }

    public static async Task<ApiResponse<T>?> ReadResponseAsync<T>(
        HttpResponseMessage response)
    {
        return await response.Content.ReadFromJsonAsync<ApiResponse<T>>(
            cancellationToken: TestContext.Current.CancellationToken);
    }

    public static void AssertSuccess<T>(
        ApiResponse<T>? response,
        string? expectedMessage = null)
    {
        Assert.NotNull(response);
        Assert.True(response.IsSuccess);
        Assert.Null(response.Errors);

        if (expectedMessage != null)
            Assert.Equal(expectedMessage, response.Message);
    }

    public static void AssertFailure<T>(
        ApiResponse<T>? response)
    {
        Assert.NotNull(response);
        Assert.False(response.IsSuccess);
        Assert.Null(response.Data);
        Assert.NotNull(response.Errors);
        Assert.NotEmpty(response.Errors);
    }


    public static async Task<HttpResponseMessage> PostAsync<T>(
        HttpClient client,
        string url,
        T request)
    {
        return await client.PostAsJsonAsync(
            url,
            request,
            cancellationToken: TestContext.Current.CancellationToken);
    }

}
