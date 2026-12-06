using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAurora.Core.Extensions;
using AmazonAurora.Core.Models;

namespace AmazonAurora.Models;

public record GlobalCluster
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalClusterIdentifier")]
    public string? GlobalClusterIdentifier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalClusterArn")]
    public string? GlobalClusterArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseName")]
    public string? DatabaseName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageEncrypted")]
    public bool? StorageEncrypted { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtection")]
    public bool? DeletionProtection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalClusterMembers")]
    public IReadOnlyList<GlobalClusterMember>? GlobalClusterMembers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlobalCluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GlobalClusterIdentifier.ValueEquals(other.GlobalClusterIdentifier)
            && GlobalClusterArn.ValueEquals(other.GlobalClusterArn)
            && Status.ValueEquals(other.Status)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && DatabaseName.ValueEquals(other.DatabaseName)
            && StorageEncrypted.ValueEquals(other.StorageEncrypted)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && GlobalClusterMembers.ValueEquals(other.GlobalClusterMembers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GlobalClusterIdentifier);
        hash.AddValue(GlobalClusterArn);
        hash.AddValue(Status);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(DatabaseName);
        hash.AddValue(StorageEncrypted);
        hash.AddValue(DeletionProtection);
        hash.AddValue(GlobalClusterMembers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
