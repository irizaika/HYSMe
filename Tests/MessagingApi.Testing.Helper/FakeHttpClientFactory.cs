using Contracts.Models;

namespace MessagingApi.Testing.Helper;

public sealed class FakeHttpClientFactory(
    IReadOnlyDictionary<string, UserSummaryDto>? usersById = null) : IHttpClientFactory
{
    private readonly IReadOnlyDictionary<string, UserSummaryDto> _usersById =
        usersById ?? TestUsers.CreateUserSummaries();

    public HttpClient CreateClient(string name)
    {
        if (!string.Equals(name, "AuthApi", StringComparison.Ordinal))
        {
            throw new ArgumentException($"Unexpected HTTP client name: {name}", nameof(name));
        }

        return new HttpClient(new FakeAuthApiHandler(_usersById))
        {
            BaseAddress = new Uri("https://auth-api.test/")
        };
    }
}
