using System.Net;
using System.Net.Http.Json;
using Contracts.Models;

namespace MessagingApi.Testing.Helper;

public sealed class FakeAuthApiHandler(
    IReadOnlyDictionary<string, UserSummaryDto> usersById) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var userId = Uri.UnescapeDataString(request.RequestUri!.Segments[^1]);
        if (!usersById.TryGetValue(userId, out var user))
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        }

        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(user)
        });
    }
}
