using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusters;

/// <summary>
/// The inputs of the RestoreDbClusterFromSnapshot operation.
/// </summary>
public sealed record RestoreDbClusterFromSnapshotRequest
{
    public required RestoreDbClusterFromSnapshotInput Body { get; init; }
}
