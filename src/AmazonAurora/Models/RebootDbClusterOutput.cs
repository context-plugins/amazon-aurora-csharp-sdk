using System.Text.Json.Serialization;
using AmazonAurora.Core.Models;

namespace AmazonAurora.Models;

public record RebootDbClusterOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RebootDBClusterResult")]
    public RebootDbClusterResult? RebootDbClusterResult { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
