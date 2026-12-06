using System.Text.Json.Serialization;
using AmazonAurora.Core.Models;

namespace AmazonAurora.Models;

public record RestoreDbClusterFromSnapshotOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RestoreDBClusterFromSnapshotResult")]
    public RestoreDbClusterFromSnapshotResult? RestoreDbClusterFromSnapshotResult { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
