
using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;

namespace Infrastructure.Helpers
{
    public sealed class ForwardUserTokenHandler(IHttpContextAccessor contextAccessor)
    : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var authorization = contextAccessor.HttpContext?
                .Request.Headers.Authorization;

            if (AuthenticationHeaderValue.TryParse(authorization, out var header) &&
                header.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase))
            {
                request.Headers.Authorization = header;
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}