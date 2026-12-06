using AmazonAurora.Models;

namespace AmazonAurora.Requests.GlobalClusters;

/// <summary>
/// The inputs of the CreateGlobalCluster operation.
/// </summary>
public sealed record CreateGlobalClusterRequest
{
    public required CreateGlobalClusterInput Body { get; init; }
}
