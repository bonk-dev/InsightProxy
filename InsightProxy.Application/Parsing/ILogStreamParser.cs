using InsightProxy.Domain.Parsing;
using InsightProxy.Domain.Traces;

namespace InsightProxy.Application.Parsing;

public interface ILogStreamParser
{
    IAsyncEnumerable<ParseTraceResult> ParseStream(Stream logStream);
    // IEnumerable<ParseTraceResult> ParseStream(string logStream);
    // IEnumerable<ParseTraceResult> ParseOne(string logObject);
}