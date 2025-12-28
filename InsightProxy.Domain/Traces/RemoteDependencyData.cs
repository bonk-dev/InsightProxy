using System.Text.Json.Serialization;
using InsightProxy.Domain.Traces.Base;

namespace InsightProxy.Domain.Traces;

public record RemoteDependencyData : BaseData
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("resultCode")]
    public string? ResultCode { get; init; }

    [JsonPropertyName("duration")]
    public string? Duration { get; init; }

    [JsonPropertyName("success")]
    public bool Success { get; init; }

    [JsonPropertyName("data")]
    public string? Data { get; init; }

    [JsonPropertyName("target")]
    public string? Target { get; init; }

    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonPropertyName("measurements")]
    public Dictionary<string, double>? Measurements { get; init; }
    
    [JsonIgnore]
    public TimeSpan ParsedDuration => 
        TimeSpan.TryParse(Duration, out var ts) ? ts : TimeSpan.Zero;
}