using AmazonAurora.Models;

namespace AmazonAurora.Requests.GlobalClusters;

/// <summary>
/// The inputs of the DescribeGlobalClusters operation.
/// </summary>
public sealed record DescribeGlobalClustersRequest
{
    public required DescribeGlobalClustersInput Body { get; init; }
}
