using System.Text.Json;
using InsightProxy.Application.Parsing;
using InsightProxy.Domain.Parsing;
using InsightProxy.Domain.Traces;

namespace InsightProxy.Infrastructure.Parsing;

public class JsonTraceParser : IJsonTraceParser
{
    public FullRawTrace DeserializeTrace(ref Utf8JsonReader reader)
    {
        var traceName = "";
        DateTime time = default;
        string? instrumentationKey = null;
        var tags = new Dictionary<string, string>();
        
        EDataType? dataType = null;
        object? data = null;
        
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName) continue;
            
            if (reader.ValueTextEquals("name")) traceName = ReadStringNotNull(ref reader, "name");
            else if (reader.ValueTextEquals("time")) time = ReadTime(ref reader);
            else if (reader.ValueTextEquals("iKey")) instrumentationKey = ReadInstrumentationKey(ref reader);
            else if (reader.ValueTextEquals("tags")) tags = ReadTags(ref reader);
            else if (reader.ValueTextEquals("data")) (dataType, data) = ReadDataAndType(ref reader);
        }
        
        var info = new TraceInfo(traceName, time, instrumentationKey, tags, dataType);
        return new FullRawTrace(info, data ?? new object());
    }

    private static (EDataType dataType, object? data) ReadDataAndType(ref Utf8JsonReader reader)
    {
        // This handles only this order: baseType, baseData
        // implement reverse order if needed
        
        // advance twice to get to the data.baseType property
        if (!reader.Read() || !reader.Read()) throw new Exception("Not enough data to read baseType");
        
        if (!reader.ValueTextEquals("baseType")) throw new Exception("Expected baseType");
        var typeRaw = ReadStringNotNull(ref reader, "baseType");
        if (!Enum.TryParse<EDataType>(typeRaw, out var type))
        {
            throw new Exception($"Unknown data type {typeRaw}");
        }
        
        // advance once to get to the data.baseData property
        if (!reader.Read()) throw new Exception("Not enough data to read baseData");
        if (!reader.ValueTextEquals("baseData")) throw new Exception("Expected baseData");
        var data = ReadDataBasedOnType(ref reader, type);
        
        return (type, data);
    }
    
    private static string ReadStringNotNull(ref Utf8JsonReader reader, string propertyName)
    {
        return !reader.Read() 
            ? throw new InvalidOperationException($"Not enough data to read {propertyName}") 
            : reader.GetString() ?? throw new InvalidOperationException($"Value was null for property {propertyName}");
    }
    
    private static DateTime ReadTime(ref Utf8JsonReader reader)
    {
        return !reader.Read() 
            ? throw new InvalidOperationException("Not enough data to read trace time") 
            : DateTime.Parse(reader.GetString() ?? throw new InvalidOperationException("Trace time is null"));
    }
    
    private static string? ReadInstrumentationKey(ref Utf8JsonReader reader)
    {
        return !reader.Read()
            ? throw new InvalidOperationException("Not enough data to read iKey")
            : reader.GetString();
    }

    private static Dictionary<string, string> ReadTags(ref Utf8JsonReader reader)
    {
        if (!reader.Read())
            throw new InvalidOperationException("Not enough data to read trace tags");
        
        return JsonSerializer.Deserialize<Dictionary<string, string>>(ref reader) ?? new Dictionary<string, string>();
    }

    private static object? ReadDataBasedOnType(ref Utf8JsonReader reader, EDataType type)
    {
        return type switch
        {
            EDataType.MessageData => JsonSerializer.Deserialize<MessageData>(ref reader),
            EDataType.MetricData => JsonSerializer.Deserialize<MetricData>(ref reader),
            EDataType.RemoteDependencyData => JsonSerializer.Deserialize<RemoteDependencyData>(ref reader),
            _ => throw new Exception($"Unknown data type {type}")
        };
    }
}