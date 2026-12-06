using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusterParameterGroups;

/// <summary>
/// The inputs of the DescribeDbClusterParameterGroups operation.
/// </summary>
public sealed record DescribeDbClusterParameterGroupsRequest
{
    public required DescribeDbClusterParameterGroupsInput Body { get; init; }
}
