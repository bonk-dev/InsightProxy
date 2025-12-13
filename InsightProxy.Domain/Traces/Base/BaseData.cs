using System.Text.Json.Serialization;

namespace InsightProxy.Domain.Traces.Base;

public abstract record BaseData
{
    [JsonPropertyName("ver")]
    public required int Version { get; init; }
    
    [JsonPropertyName("properties")]
    public Dictionary<string, string> Properties { get; init; } = [];
}