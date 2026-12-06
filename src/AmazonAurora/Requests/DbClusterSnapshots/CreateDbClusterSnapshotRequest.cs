using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusterSnapshots;

/// <summary>
/// The inputs of the CreateDbClusterSnapshot operation.
/// </summary>
public sealed record CreateDbClusterSnapshotRequest
{
    public required CreateDbClusterSnapshotInput Body { get; init; }
}
