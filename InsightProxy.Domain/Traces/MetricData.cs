using System.Text.Json.Serialization;
using InsightProxy.Domain.Traces.Base;

namespace InsightProxy.Domain.Traces;

public record MetricData : BaseData
{
    [JsonPropertyName("metrics")]
    public required MetricsObject[] Metrics { get; init; }

    public record MetricsObject()
    {
        [JsonPropertyName("name")]
        public required string Name { get; init; }
        
        [JsonPropertyName("kind")]
        public required string Kind { get; init; }
        
        [JsonPropertyName("value")]
        public required double Value { get; init; }
        
        [JsonPropertyName("count")]
        public required int Count { get; init; }
        
        [JsonPropertyName("min")]
        public required double Min { get; init; }
        
        [JsonPropertyName("max")]
        public required double Max { get; init; }
        
        [JsonPropertyName("stdDev")]
        public required double StandardDeviation { get; init; }
    }
}