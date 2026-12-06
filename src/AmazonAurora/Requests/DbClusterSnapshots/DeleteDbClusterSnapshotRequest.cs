using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusterSnapshots;

/// <summary>
/// The inputs of the DeleteDbClusterSnapshot operation.
/// </summary>
public sealed record DeleteDbClusterSnapshotRequest
{
    public required DeleteDbClusterSnapshotInput Body { get; init; }
}
