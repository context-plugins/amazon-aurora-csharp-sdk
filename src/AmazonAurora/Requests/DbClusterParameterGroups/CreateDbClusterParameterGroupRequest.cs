using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbClusterParameterGroups;

/// <summary>
/// The inputs of the CreateDbClusterParameterGroup operation.
/// </summary>
public sealed record CreateDbClusterParameterGroupRequest
{
    public required CreateDbClusterParameterGroupInput Body { get; init; }
}
