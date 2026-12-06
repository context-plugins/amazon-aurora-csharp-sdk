using System.Text.Json.Serialization;
using AmazonAurora.Core.Models;

namespace AmazonAurora.Models;

public record DescribeDbClusterParameterGroupsOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DescribeDBClusterParameterGroupsResult")]
    public DescribeDbClusterParameterGroupsResult? DescribeDbClusterParameterGroupsResult { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
