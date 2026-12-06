using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonAurora.Core.ErrorResponse;
using AmazonAurora.Core.Models;

namespace AmazonAurora.Core.Response;

internal sealed class RawErrorBodyResponse : IResponse<RawError>
{
    public static RawErrorBodyResponse Instance { get; } = new();

    private RawErrorBodyResponse() { }

    public HttpCompletionOption Completion => HttpCompletionOption.ResponseContentRead;

    public ValueTask<RawError> Map(ResponseContext context, CancellationToken cancellationToken) =>
        new(RawError.Create(context.Response, cancellationToken));
}
