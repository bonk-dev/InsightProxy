using System.Text.Json;
using InsightProxy.Domain.Parsing;
using InsightProxy.Domain.Traces;
using InsightProxy.Infrastructure.Parsing;

namespace InsightProxy.Infrastructure.Tests.Parsing;

public class JsonTraceParserTests
{
    private readonly JsonTraceParser _parser = new();
    
    [Test]
    public void DeserializeTrace_ValidAppTracesJson_ReturnsPopulatedTelemetry()
    {
        var data = """
                   {
                       "name": "AppTraces",
                       "time": "2025-12-13T13:28:10.3067757Z",
                       "iKey": "c05a6455-9dc3-44a6-b857-f09e758b4fc9",
                       "tags": {
                           "ai.application.ver": "1.0.0.0",
                           "ai.cloud.roleInstance": "ARCH-BONK",
                           "ai.operation.id": "be3feeb148fe4b31a1b0a3f8e601dcae",
                           "ai.operation.parentId": "2adf8317d6598863",
                           "ai.internal.sdkVersion": "azurefunctions-netiso: 2.50.0+a50707eb2c462098f6885a0c45d82956e0",
                           "ai.internal.nodeName": "localhost:7244"
                       },
                       "data": {
                           "baseType": "MessageData",
                           "baseData": {
                               "ver": 2,
                               "message": "TestFunction being called",
                               "severityLevel": "Information",
                               "properties": {
                                   "InvocationId": "4532c060-6a17-4972-a5cd-11351795c2cd",
                                   "AzureFunctions_FunctionName": "TestFunction",
                                   "DeveloperMode": "true",
                                   "AzureFunctions_InvocationId": "4532c060-6a17-4972-a5cd-11351795c2cd",
                                   "ParentId": "3da21246172a8181",
                                   "SpanId": "2adf8317d6598863",
                                   "OriginalFormat": "TestFunction being called",
                                   "CategoryName": "DPago.AppInsightDemo.TestFunction",
                                   "TraceId": "be3feeb148fe4b31a1b0a3f8e601dcae"
                               }
                           }
                       }
                   }
                   """u8;
        var reader = new Utf8JsonReader(data);
        var trace = _parser.DeserializeTrace(ref reader);
        
        Assert.That(trace, Is.Not.Null);
        
        Assert.Multiple(() =>
        {
            // 1. Top Level Metadata
            Assert.That(trace.Info.Name, Is.EqualTo("AppTraces"));
            Assert.That(trace.Info.InstrumentationKey, Is.EqualTo("c05a6455-9dc3-44a6-b857-f09e758b4fc9"));
            Assert.That(trace.Info.Time, Is.EqualTo(DateTime.Parse("2025-12-13T13:28:10.3067757Z")));

            // 2. Tags
            Assert.That(trace.Info.Tags, Contains.Key("ai.cloud.roleInstance"));
            Assert.That(trace.Info.Tags["ai.cloud.roleInstance"], Is.EqualTo("ARCH-BONK"));
            Assert.That(trace.Info.Tags["ai.operation.id"], Is.EqualTo("be3feeb148fe4b31a1b0a3f8e601dcae"));

            // 3. Data / BaseData
            Assert.That(trace.Info.DataType, Is.EqualTo(EDataType.MessageData));
            
            var messageDataRaw = trace.Data;
            Assert.That(messageDataRaw, Is.TypeOf<MessageData>());
            var messageData = (MessageData)messageDataRaw;
            
            Assert.That(messageData.Message, Is.EqualTo("TestFunction being called"));
            Assert.That(messageData.SeverityLevel, Is.EqualTo(ESeverityLevel.Information));

            // 4. Custom Properties
            Assert.That(messageData.Properties, Contains.Key("InvocationId"));
            Assert.That(messageData.Properties["CategoryName"], Is.EqualTo("DPago.AppInsightDemo.TestFunction"));
        });
    }
}