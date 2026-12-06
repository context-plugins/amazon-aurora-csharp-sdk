using AmazonAurora.Models;

namespace AmazonAurora.Requests.DbInstances;

/// <summary>
/// The inputs of the DeleteDbInstance operation.
/// </summary>
public sealed record DeleteDbInstanceRequest
{
    public required DeleteDbInstanceInput Body { get; init; }
}
