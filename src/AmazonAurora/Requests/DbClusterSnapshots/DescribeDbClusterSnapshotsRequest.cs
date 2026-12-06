using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusterSnapshots;

/// <summary>
/// The inputs of the DescribeDbClusterSnapshots operation.
/// </summary>
public sealed record DescribeDbClusterSnapshotsRequest
{
    public required DescribeDbClusterSnapshotsInput Body { get; init; }
}
