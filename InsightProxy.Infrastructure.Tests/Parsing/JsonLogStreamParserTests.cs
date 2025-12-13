using System.Text;
using System.Text.Json;
using InsightProxy.Application.Parsing;
using InsightProxy.Domain.Parsing;
using InsightProxy.Infrastructure.Parsing;

namespace InsightProxy.Infrastructure.Tests.Parsing;

public class JsonLogStreamParserTests
{
    [Test]
    public async Task ParseStream_SplitsLineFeedSeparatedJson_Correctly()
    {
        // Arrange
        // We use a fake to verify the stream splitting logic without testing the actual parsing
        var fakeParser = new FakeJsonTraceParser();
        var streamParser = new JsonLogStreamParser(fakeParser);
        
        const string json1 = "{\"id\":1}";
        const string json2 = "{\"id\":2}";
        const string json3 = "{\"id\":3}";

        // Note: The input string has line feeds (\n) between items
        const string inputData = $"{json1}\n{json2}\n{json3}";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(inputData));

        // Act
        var results = new List<ParseTraceResult>();
        await foreach (var result in streamParser.ParseStream(stream))
        {
            results.Add(result);
        }

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(results, Has.Count.EqualTo(3), "Should have parsed 3 distinct lines");
            
            Assert.That(fakeParser.ReceivedSegments, Has.Count.EqualTo(3));
            Assert.That(fakeParser.ReceivedSegments[0], Is.EqualTo(json1));
            Assert.That(fakeParser.ReceivedSegments[1], Is.EqualTo(json2));
            Assert.That(fakeParser.ReceivedSegments[2], Is.EqualTo(json3));
        });
    }

    [Test]
    public async Task ParseStream_HandlesMalformedJson_WithoutCrashing()
    {
        // Arrange
        var fakeParser = new FakeJsonTraceParser();
        var streamParser = new JsonLogStreamParser(fakeParser);

        // Input contains one valid line and one line that will trigger an exception in the parser
        const string inputData = "{\"valid\":true}\nTHIS_IS_NOT_JSON";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(inputData));

        // Act
        var results = new List<ParseTraceResult>();
        await foreach (var result in streamParser.ParseStream(stream))
        {
            results.Add(result);
        }

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(results, Has.Count.EqualTo(2));

            Assert.That(results[0].Exception, Is.Null);
            Assert.That(results[0].Trace, Is.Not.Null);

            Assert.That(results[1].Exception, Is.Not.Null);
            Assert.That(results[1].Trace, Is.Null);
        });
    }
    
    private class FakeJsonTraceParser : IJsonTraceParser
    {
        public List<string> ReceivedSegments { get; } = [];

        public FullRawTrace DeserializeTrace(ref Utf8JsonReader reader)
        {
            try
            {
                using var doc = JsonDocument.ParseValue(ref reader);
                ReceivedSegments.Add(doc.RootElement.ToString());
            }
            catch (JsonException)
            {
                throw new InvalidOperationException("Parser failed");
            }

            return new FullRawTrace(
                new TraceInfo("", default, null, [], EDataType.MessageData),
                null!);
        }
    }
}