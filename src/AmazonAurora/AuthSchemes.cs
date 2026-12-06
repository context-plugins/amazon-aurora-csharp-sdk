using AmazonAurora.Core;
using AmazonAurora.Core.Authentication;
using AmazonAurora.Core.Authentication.ApiKey;

namespace AmazonAurora;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonAuroraClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_AURORA_SIGV4"));
    }
}
