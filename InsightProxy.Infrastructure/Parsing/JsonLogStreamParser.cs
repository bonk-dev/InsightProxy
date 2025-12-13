using System.Buffers;
using System.IO.Pipelines;
using System.Text.Json;
using InsightProxy.Application.Parsing;
using InsightProxy.Domain.Parsing;
namespace InsightProxy.Infrastructure.Parsing;

public class JsonLogStreamParser(IJsonTraceParser traceParser) : ILogStreamParser
{
    // 0x0A = Line Feed
    private const byte Separator = 0xA;
    
    public async IAsyncEnumerable<ParseTraceResult> ParseStream(Stream logStream)
    {
        var reader = PipeReader.Create(logStream);
        var readResult = await reader.ReadAsync();
        
        while (readResult is { IsCompleted: false, Buffer.IsEmpty: false })
        {
            var separatorPos = readResult.Buffer.PositionOf(Separator);
            var utf8Reader = new Utf8JsonReader(
                separatorPos.HasValue 
                    ? readResult.Buffer.Slice(0, separatorPos.Value) 
                    : readResult.Buffer);

            FullRawTrace? trace = null;
            Exception? error = null;
            try
            {
                trace = traceParser.DeserializeTrace(ref utf8Reader);
            }
            catch (Exception ex)
            {
                error = ex;
            }
            yield return new ParseTraceResult(trace, error);
            
            reader.AdvanceTo(
                separatorPos == null 
                    ? readResult.Buffer.End 
                    : readResult.Buffer.GetPosition(1, separatorPos.Value));
            
            readResult = await reader.ReadAsync();
        }
    }
}