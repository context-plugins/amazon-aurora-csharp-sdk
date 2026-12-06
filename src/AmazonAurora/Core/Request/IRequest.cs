using System.Net.Http;

namespace AmazonAurora.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
