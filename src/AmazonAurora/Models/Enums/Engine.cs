using System;
using System.Text.Json.Serialization;
using AmazonAurora.Core.Enum;

namespace AmazonAurora.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Engine>))]
public sealed class Engine : OpenStringEnum<Engine>
{
    private Engine(string value) : base(value)
    {
    }

    public static readonly Engine AuroraMysql = new("aurora-mysql");

    public static readonly Engine AuroraPostgresql = new("aurora-postgresql");

    public TResult Match<TResult>(Func<TResult> onAuroraMysql,
        Func<TResult> onAuroraPostgresql,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AuroraMysql => onAuroraMysql(),
            _ when this == AuroraPostgresql => onAuroraPostgresql(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuroraMysql, Action onAuroraPostgresql, Action<string> otherwise)
    {
        if (this == AuroraMysql) onAuroraMysql();
        else if (this == AuroraPostgresql) onAuroraPostgresql();
        else otherwise(Value);
    }
}
