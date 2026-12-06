using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAurora.Core.Extensions;
using AmazonAurora.Core.Models;

namespace AmazonAurora.Models;

public record CreateDbClusterParameterGroupInput
{
    [JsonPropertyName("DBClusterParameterGroupName")]
    public required string DbClusterParameterGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("DBParameterGroupFamily")]
    public required string DbParameterGroupFamily
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDbClusterParameterGroupInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbClusterParameterGroupName.ValueEquals(other.DbClusterParameterGroupName)
            && DbParameterGroupFamily.ValueEquals(other.DbParameterGroupFamily)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbClusterParameterGroupName);
        hash.AddValue(DbParameterGroupFamily);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
