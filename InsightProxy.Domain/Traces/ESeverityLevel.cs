using System.Text.Json.Serialization;

namespace InsightProxy.Domain.Traces;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ESeverityLevel
{
    Information,
    Warning,
    Error
}