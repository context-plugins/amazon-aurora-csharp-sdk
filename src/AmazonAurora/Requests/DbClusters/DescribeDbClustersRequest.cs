using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusters;

/// <summary>
/// The inputs of the DescribeDbClusters operation.
/// </summary>
public sealed record DescribeDbClustersRequest
{
    public required DescribeDbClustersInput Body { get; init; }
}
