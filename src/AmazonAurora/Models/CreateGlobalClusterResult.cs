using System.Text.Json.Serialization;
using AmazonAurora.Core.Models;

namespace AmazonAurora.Models;

public record CreateGlobalClusterResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalCluster")]
    public GlobalCluster? GlobalCluster { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
