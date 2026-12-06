using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusterEndpoints;

/// <summary>
/// The inputs of the CreateDbClusterEndpoint operation.
/// </summary>
public sealed record CreateDbClusterEndpointRequest
{
    public required CreateDbClusterEndpointInput Body { get; init; }
}
