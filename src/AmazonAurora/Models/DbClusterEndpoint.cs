using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAurora.Core.Extensions;
using AmazonAurora.Core.Models;

namespace AmazonAurora.Models;

public record DbClusterEndpoint
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterEndpointIdentifier")]
    public string? DbClusterEndpointIdentifier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterIdentifier")]
    public string? DbClusterIdentifier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterEndpointArn")]
    public string? DbClusterEndpointArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoint")]
    public string? Endpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointType")]
    public string? EndpointType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomEndpointType")]
    public string? CustomEndpointType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaticMembers")]
    public IReadOnlyList<string>? StaticMembers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludedMembers")]
    public IReadOnlyList<string>? ExcludedMembers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DbClusterEndpoint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbClusterEndpointIdentifier.ValueEquals(other.DbClusterEndpointIdentifier)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && DbClusterEndpointArn.ValueEquals(other.DbClusterEndpointArn)
            && Endpoint.ValueEquals(other.Endpoint)
            && Status.ValueEquals(other.Status)
            && EndpointType.ValueEquals(other.EndpointType)
            && CustomEndpointType.ValueEquals(other.CustomEndpointType)
            && StaticMembers.ValueEquals(other.StaticMembers)
            && ExcludedMembers.ValueEquals(other.ExcludedMembers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbClusterEndpointIdentifier);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(DbClusterEndpointArn);
        hash.AddValue(Endpoint);
        hash.AddValue(Status);
        hash.AddValue(EndpointType);
        hash.AddValue(CustomEndpointType);
        hash.AddValue(StaticMembers);
        hash.AddValue(ExcludedMembers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
