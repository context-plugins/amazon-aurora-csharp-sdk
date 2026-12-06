using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusters;

/// <summary>
/// The inputs of the CreateDbCluster operation.
/// </summary>
public sealed record CreateDbClusterRequest
{
    public required CreateDbClusterInput Body { get; init; }
}
