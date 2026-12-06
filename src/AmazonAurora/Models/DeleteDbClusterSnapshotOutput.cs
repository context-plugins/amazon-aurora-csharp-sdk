using System.Text.Json.Serialization;
using AmazonAurora.Core.Models;

namespace AmazonAurora.Models;

public record DeleteDbClusterSnapshotOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeleteDBClusterSnapshotResult")]
    public DeleteDbClusterSnapshotResult? DeleteDbClusterSnapshotResult { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
