using System.Net.Http;
using AmazonAurora.Api;
using AmazonAurora.Core;
using AmazonAurora.Core.Configuration;
using AmazonAurora.Core.Logging;
using AmazonAurora.Core.Models;

namespace AmazonAurora;

/// <summary>
/// Amazon Aurora is a MySQL and PostgreSQL-compatible relational database built for the cloud that combines the performance and availability of traditional enterprise databases with the simplicity and cost-effectiveness of open source databases. The Aurora API is accessed through the Amazon RDS API.
/// </summary>
public sealed class AmazonAuroraClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonAuroraClient(HttpClient httpClient, AmazonAuroraClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonAuroraClient/2014-10-31 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2014-10-31"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_AURORA_LOG"),
            "AmazonAuroraClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    /// <summary>
    /// Operations for managing Aurora cluster endpoints
    /// </summary>
    public DbClusterEndpoints DbClusterEndpoints => field ??= new DbClusterEndpoints(_rawClient, _server, _auth);

    /// <summary>
    /// Operations for managing Aurora cluster parameter groups
    /// </summary>
    public DbClusterParameterGroups DbClusterParameterGroups =>
        field ??= new DbClusterParameterGroups(_rawClient, _server, _auth);

    /// <summary>
    /// Operations for managing Aurora cluster snapshots
    /// </summary>
    public DbClusterSnapshots DbClusterSnapshots => field ??= new DbClusterSnapshots(_rawClient, _server, _auth);

    /// <summary>
    /// Operations for managing Aurora DB clusters
    /// </summary>
    public DbClusters DbClusters => field ??= new DbClusters(_rawClient, _server, _auth);

    /// <summary>
    /// Operations for managing Aurora DB instances within clusters
    /// </summary>
    public DbInstances DbInstances => field ??= new DbInstances(_rawClient, _server, _auth);

    /// <summary>
    /// Operations for managing Aurora Global Databases
    /// </summary>
    public GlobalClusters GlobalClusters => field ??= new GlobalClusters(_rawClient, _server, _auth);
}
