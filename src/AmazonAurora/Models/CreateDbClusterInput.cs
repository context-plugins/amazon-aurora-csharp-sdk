using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAurora.Core.Extensions;
using AmazonAurora.Core.Models;
using AmazonAurora.Models.Enums;

namespace AmazonAurora.Models;

public record CreateDbClusterInput
{
    [JsonPropertyName("DBClusterIdentifier")]
    public required string DbClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Engine")]
    public required Engine Engine
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUsername")]
    public string? MasterUsername { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUserPassword")]
    public string? MasterUserPassword { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseName")]
    public string? DatabaseName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSubnetGroupName")]
    public string? DbSubnetGroupName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSecurityGroupIds")]
    public IReadOnlyList<string>? VpcSecurityGroupIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupRetentionPeriod")]
    public int? BackupRetentionPeriod { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterParameterGroupName")]
    public string? DbClusterParameterGroupName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageEncrypted")]
    public bool? StorageEncrypted { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtection")]
    public bool? DeletionProtection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableCloudwatchLogsExports")]
    public IReadOnlyList<string>? EnableCloudwatchLogsExports { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDbClusterInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && MasterUsername.ValueEquals(other.MasterUsername)
            && MasterUserPassword.ValueEquals(other.MasterUserPassword)
            && DatabaseName.ValueEquals(other.DatabaseName)
            && DbSubnetGroupName.ValueEquals(other.DbSubnetGroupName)
            && VpcSecurityGroupIds.ValueEquals(other.VpcSecurityGroupIds)
            && BackupRetentionPeriod.ValueEquals(other.BackupRetentionPeriod)
            && DbClusterParameterGroupName.ValueEquals(other.DbClusterParameterGroupName)
            && StorageEncrypted.ValueEquals(other.StorageEncrypted)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && Tags.ValueEquals(other.Tags)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && EnableCloudwatchLogsExports.ValueEquals(other.EnableCloudwatchLogsExports)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(MasterUsername);
        hash.AddValue(MasterUserPassword);
        hash.AddValue(DatabaseName);
        hash.AddValue(DbSubnetGroupName);
        hash.AddValue(VpcSecurityGroupIds);
        hash.AddValue(BackupRetentionPeriod);
        hash.AddValue(DbClusterParameterGroupName);
        hash.AddValue(StorageEncrypted);
        hash.AddValue(KmsKeyId);
        hash.AddValue(Tags);
        hash.AddValue(DeletionProtection);
        hash.AddValue(EnableCloudwatchLogsExports);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
