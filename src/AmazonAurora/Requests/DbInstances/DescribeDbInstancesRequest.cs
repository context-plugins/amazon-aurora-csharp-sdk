using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbInstances;

/// <summary>
/// The inputs of the DescribeDbInstances operation.
/// </summary>
public sealed record DescribeDbInstancesRequest
{
    public required DescribeDbInstancesInput Body { get; init; }
}
