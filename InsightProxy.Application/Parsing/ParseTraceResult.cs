using InsightProxy.Domain.Parsing;

namespace InsightProxy.Application.Parsing;

public record ParseTraceResult(FullRawTrace? Trace, Exception? Exception);