using System;
using System.Text.Json.Serialization;
using AmazonAurora.Core.Enum;

namespace AmazonAurora.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EndpointType>))]
public sealed class EndpointType : OpenStringEnum<EndpointType>
{
    private EndpointType(string value) : base(value)
    {
    }

    public static readonly EndpointType Reader = new("READER");

    public static readonly EndpointType Any = new("ANY");

    public TResult Match<TResult>(Func<TResult> onReader, Func<TResult> onAny, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Reader => onReader(),
            _ when this == Any => onAny(),
            _ => otherwise(Value)
        };

    public void Match(Action onReader, Action onAny, Action<string> otherwise)
    {
        if (this == Reader) onReader();
        else if (this == Any) onAny();
        else otherwise(Value);
    }
}
