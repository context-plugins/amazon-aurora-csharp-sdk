using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAurora.Core.Extensions;
using AmazonAurora.Core.Models;

namespace AmazonAurora.Models;

public record ModifyDbClusterInput
{
    [JsonPropertyName("DBClusterIdentifier")]
    public required string DbClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewDBClusterIdentifier")]
    public string? NewDbClusterIdentifier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupRetentionPeriod")]
    public int? BackupRetentionPeriod { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterParameterGroupName")]
    public string? DbClusterParameterGroupName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSecurityGroupIds")]
    public IReadOnlyList<string>? VpcSecurityGroupIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplyImmediately")]
    public bool? ApplyImmediately { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUserPassword")]
    public string? MasterUserPassword { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtection")]
    public bool? DeletionProtection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyDbClusterInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && NewDbClusterIdentifier.ValueEquals(other.NewDbClusterIdentifier)
            && BackupRetentionPeriod.ValueEquals(other.BackupRetentionPeriod)
            && DbClusterParameterGroupName.ValueEquals(other.DbClusterParameterGroupName)
            && VpcSecurityGroupIds.ValueEquals(other.VpcSecurityGroupIds)
            && ApplyImmediately.ValueEquals(other.ApplyImmediately)
            && MasterUserPassword.ValueEquals(other.MasterUserPassword)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(NewDbClusterIdentifier);
        hash.AddValue(BackupRetentionPeriod);
        hash.AddValue(DbClusterParameterGroupName);
        hash.AddValue(VpcSecurityGroupIds);
        hash.AddValue(ApplyImmediately);
        hash.AddValue(MasterUserPassword);
        hash.AddValue(DeletionProtection);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
