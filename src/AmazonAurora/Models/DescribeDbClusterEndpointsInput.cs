using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAurora.Core.Extensions;
using AmazonAurora.Core.Models;

namespace AmazonAurora.Models;

public record DescribeDbClusterEndpointsInput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterIdentifier")]
    public string? DbClusterIdentifier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterEndpointIdentifier")]
    public string? DbClusterEndpointIdentifier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Filters")]
    public IReadOnlyList<Filter>? Filters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxRecords")]
    public int? MaxRecords { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeDbClusterEndpointsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && DbClusterEndpointIdentifier.ValueEquals(other.DbClusterEndpointIdentifier)
            && Filters.ValueEquals(other.Filters)
            && MaxRecords.ValueEquals(other.MaxRecords)
            && Marker.ValueEquals(other.Marker)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(DbClusterEndpointIdentifier);
        hash.AddValue(Filters);
        hash.AddValue(MaxRecords);
        hash.AddValue(Marker);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
