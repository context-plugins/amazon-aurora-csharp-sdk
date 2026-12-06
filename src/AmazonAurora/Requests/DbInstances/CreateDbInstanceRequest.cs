using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbInstances;

/// <summary>
/// The inputs of the CreateDbInstance operation.
/// </summary>
public sealed record CreateDbInstanceRequest
{
    public required CreateDbInstanceInput Body { get; init; }
}
