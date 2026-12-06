using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusters;

/// <summary>
/// The inputs of the StartDbCluster operation.
/// </summary>
public sealed record StartDbClusterRequest
{
    public required StartDbClusterInput Body { get; init; }
}
