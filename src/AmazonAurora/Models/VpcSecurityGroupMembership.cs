using System.Text.Json.Serialization;
using AmazonAurora.Core.Models;

namespace AmazonAurora.Models;

public record VpcSecurityGroupMembership
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSecurityGroupId")]
    public string? VpcSecurityGroupId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
