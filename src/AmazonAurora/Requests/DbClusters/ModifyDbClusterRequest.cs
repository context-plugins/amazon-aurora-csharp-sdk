using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusters;

/// <summary>
/// The inputs of the ModifyDbCluster operation.
/// </summary>
public sealed record ModifyDbClusterRequest
{
    public required ModifyDbClusterInput Body { get; init; }
}
