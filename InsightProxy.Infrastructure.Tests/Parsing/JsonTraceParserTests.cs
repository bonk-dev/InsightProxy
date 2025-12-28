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

    [Test]
    public void DeserializeTrace_ValidAppMetricsJson_ReturnsPopulatedMetrics()
    {
        var data = """
                   {
                     "name": "AppMetrics",
                     "time": "2025-12-28T15:43:35.0000000Z",
                     "iKey": "c05a6455-9dc3-44a6-b857-f09e758b4fc9",
                     "tags": {
                       "ai.application.ver": "1.0.0.0",
                       "ai.cloud.roleInstance": "ARCH-BONK",
                       "ai.internal.sdkVersion": "azurefunctions-netiso: 2.50.0+a50707eb2c462098f6885a0c45d82956e0",
                       "ai.internal.nodeName": "localhost:7244"
                     },
                     "data": {
                       "baseType": "MetricData",
                       "baseData": {
                         "ver": 2,
                         "metrics": [
                           {
                             "name": "Dependency duration",
                             "kind": "Aggregation",
                             "value": 103.834,
                             "count": 1,
                             "min": 103.834,
                             "max": 103.834,
                             "stdDev": 0
                           }
                         ],
                         "properties": {
                           "dependency/target": "Unknown",
                           "DeveloperMode": "true",
                           "Dependency.Success": "True",
                           "operation/synthetic": "False",
                           "dependency/resultCode": "Unknown",
                           "cloud/roleInstance": "ARCH-BONK",
                           "_MS.AggregationIntervalMs": "26000",
                           "_MS.IsAutocollected": "True",
                           "cloud/roleName": "Unknown",
                           "_MS.MetricId": "dependencies/duration",
                           "dependency/performanceBucket": "<250ms",
                           "Dependency.Type": "InProc"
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
            Assert.That(trace.Info.Name, Is.EqualTo("AppMetrics"));
            Assert.That(trace.Info.InstrumentationKey, Is.EqualTo("c05a6455-9dc3-44a6-b857-f09e758b4fc9"));
            Assert.That(trace.Info.Time, Is.EqualTo(DateTime.Parse("2025-12-28T15:43:35.0000000Z")));

            Assert.That(trace.Info.Tags, Has.Count.GreaterThanOrEqualTo(4));
            Assert.That(trace.Info.Tags["ai.cloud.roleInstance"], Is.EqualTo("ARCH-BONK"));
            Assert.That(trace.Info.Tags["ai.application.ver"], Is.EqualTo("1.0.0.0"));

            Assert.That(trace.Info.DataType, Is.EqualTo(EDataType.MetricData));
            Assert.That(trace.Data, Is.TypeOf<MetricData>());

            var metricData = (MetricData)trace.Data;
            
            Assert.That(metricData.Version, Is.EqualTo(2)); 
            
            Assert.That(metricData.Metrics, Is.Not.Null);
            Assert.That(metricData.Metrics, Has.Length.EqualTo(1));

            var metric = metricData.Metrics[0];
            Assert.That(metric.Name, Is.EqualTo("Dependency duration"));
            Assert.That(metric.Kind, Is.EqualTo("Aggregation"));
            Assert.That(metric.Value, Is.EqualTo(103.834m));
            Assert.That(metric.Count, Is.EqualTo(1));
            Assert.That(metric.Min, Is.EqualTo(103.834d));
            Assert.That(metric.Max, Is.EqualTo(103.834d));
            Assert.That(metric.StandardDeviation, Is.EqualTo(0d));

            Assert.That(metricData.Properties, Is.Not.Null);
            Assert.That(metricData.Properties, Has.Count.EqualTo(12));

            Assert.That(metricData.Properties["Dependency.Type"], Is.EqualTo("InProc"));

            Assert.That(metricData.Properties["Dependency.Success"], Is.EqualTo("True"));

            Assert.That(metricData.Properties["_MS.MetricId"], Is.EqualTo("dependencies/duration"));
            Assert.That(metricData.Properties["dependency/performanceBucket"], Is.EqualTo("<250ms"));
        });
    }

    [Test]
    public void DeserializeTrace_ValidRemoteDependencyJson_ReturnsPopulatedDependency()
    {
        var data = """
                   {
                     "name": "AppDependencies",
                     "time": "2025-12-28T16:19:06.6061791Z",
                     "iKey": "c05a6455-9dc3-44a6-b857-f09e758b4fc9",
                     "tags": {
                       "ai.application.ver": "1.0.0.0",
                       "ai.cloud.roleInstance": "ARCH-BONK",
                       "ai.operation.id": "6801f1ca8dc01669a931576fc3664d8c",
                       "ai.internal.sdkVersion": "azurefunctions-netiso: 2.50.0+a50707eb2c462098f6885a0c45d82956e0",
                       "ai.internal.nodeName": "localhost:7244"
                     },
                     "data": {
                       "baseType": "RemoteDependencyData",
                       "baseData": {
                         "ver": 2,
                         "name": "POST /AzureFunctionsRpcMessages.FunctionRpc/EventStream",
                         "id": "605cf770976277c6",
                         "data": "http://127.0.0.1:36347/AzureFunctionsRpcMessages.FunctionRpc/EventStream",
                         "duration": "00:00:00.1606726",
                         "resultCode": "200",
                         "success": true,
                         "type": "Http",
                         "target": "127.0.0.1:36347",
                         "properties": {
                           "_MS.ProcessedByMetricExtractors": "(Name:'Dependencies', Ver:'1.1')",
                           "DeveloperMode": "true"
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
            Assert.That(trace.Info.Name, Is.EqualTo("AppDependencies"));
            Assert.That(trace.Info.InstrumentationKey, Is.EqualTo("c05a6455-9dc3-44a6-b857-f09e758b4fc9"));
            Assert.That(trace.Info.Time, Is.EqualTo(DateTime.Parse("2025-12-28T16:19:06.6061791Z")));

            Assert.That(trace.Info.Tags, Has.Count.GreaterThanOrEqualTo(5));
            Assert.That(trace.Info.Tags["ai.cloud.roleInstance"], Is.EqualTo("ARCH-BONK"));
            Assert.That(trace.Info.Tags["ai.operation.id"], Is.EqualTo("6801f1ca8dc01669a931576fc3664d8c"));

            Assert.That(trace.Info.DataType, Is.EqualTo(EDataType.RemoteDependencyData));
            Assert.That(trace.Data, Is.TypeOf<RemoteDependencyData>());

            var depData = (RemoteDependencyData)trace.Data;

            Assert.That(depData.Version, Is.EqualTo(2));

            Assert.That(depData.Id, Is.EqualTo("605cf770976277c6"));
            Assert.That(depData.Name, Is.EqualTo("POST /AzureFunctionsRpcMessages.FunctionRpc/EventStream"));
            Assert.That(depData.ResultCode, Is.EqualTo("200"));
            Assert.That(depData.Success, Is.True);
            Assert.That(depData.Type, Is.EqualTo("Http"));
            Assert.That(depData.Target, Is.EqualTo("127.0.0.1:36347"));
            Assert.That(depData.Data,
                Is.EqualTo("http://127.0.0.1:36347/AzureFunctionsRpcMessages.FunctionRpc/EventStream"));

            Assert.That(depData.Duration, Is.EqualTo("00:00:00.1606726"));

            Assert.That(depData.Properties, Is.Not.Null);
            Assert.That(depData.Properties, Has.Count.EqualTo(2));
            Assert.That(depData.Properties["DeveloperMode"], Is.EqualTo("true"));
            Assert.That(depData.Properties.ContainsKey("_MS.ProcessedByMetricExtractors"), Is.True);
        });
    }
}