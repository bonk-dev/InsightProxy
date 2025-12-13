using System.Text.Json.Serialization;
using InsightProxy.Domain.Traces.Base;

namespace InsightProxy.Domain.Traces;

public record MessageData : BaseData
{
    [JsonPropertyName("message")]
    public required string Message { get; init; }
    
    [JsonPropertyName("severityLevel")]
    public required ESeverityLevel SeverityLevel { get; init; }
}