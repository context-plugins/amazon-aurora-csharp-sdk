using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusters;

/// <summary>
/// The inputs of the DeleteDbCluster operation.
/// </summary>
public sealed record DeleteDbClusterRequest
{
    public required DeleteDbClusterInput Body { get; init; }
}
