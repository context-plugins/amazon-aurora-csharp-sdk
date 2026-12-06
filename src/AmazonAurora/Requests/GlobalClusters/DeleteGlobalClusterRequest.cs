using AmazonAurora.Models;

namespace AmazonAurora.Requests.GlobalClusters;

/// <summary>
/// The inputs of the DeleteGlobalCluster operation.
/// </summary>
public sealed record DeleteGlobalClusterRequest
{
    public required DeleteGlobalClusterInput Body { get; init; }
}
