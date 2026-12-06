using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusters;

/// <summary>
/// The inputs of the RebootDbCluster operation.
/// </summary>
public sealed record RebootDbClusterRequest
{
    public required RebootDbClusterInput Body { get; init; }
}
