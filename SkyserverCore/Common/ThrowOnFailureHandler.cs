using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SkyserverCore.Common
{
    public class ThrowOnFailureHandler : DelegatingHandler
    {
        // Clients created with this name keep the raw response so the caller can report the failure itself.
        public const string UncheckedClientName = "unchecked";

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = await base.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();
            return response;
        }
    }
}
