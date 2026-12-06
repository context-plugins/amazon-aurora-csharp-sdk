using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusterEndpoints;

/// <summary>
/// The inputs of the DescribeDbClusterEndpoints operation.
/// </summary>
public sealed record DescribeDbClusterEndpointsRequest
{
    public required DescribeDbClusterEndpointsInput Body { get; init; }
}
