using System.Text.Json.Serialization;

namespace InsightProxy.Domain.Parsing;

public record TraceInfo(
    string Name, 
    DateTime Time, 
    string? InstrumentationKey, 
    Dictionary<string, string> Tags,
    [property: JsonConverter(typeof(JsonStringEnumConverter))] EDataType? DataType);