using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusters;

/// <summary>
/// The inputs of the StopDbCluster operation.
/// </summary>
public sealed record StopDbClusterRequest
{
    public required StopDbClusterInput Body { get; init; }
}
