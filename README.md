# InsightProxy

Use this app to debug your classic Application Insights logging.

![UI](assets/ui.webp)

## Usage

Set `LiveEndpoint` in your `APPLICATIONINSIGHTS_CONNECTION_STRING` to http://127.0.0.1:5203 and run the
[InsightProxy.Api](InsightProxy.Api/) ASP.NET Core app.

Example:
```
"APPLICATIONINSIGHTS_CONNECTION_STRING": "InstrumentationKey=c4188901-c5f5-4581-a4ab-6671bb43dff4;IngestionEndpoint=http://127.0.0.1:5203/;LiveEndpoint=https://polandcentral.livediagnostics.monitor.azure.com/;ApplicationId=fee1b4b4-8356-40c6-8aaa-afb4c09cc539"
```

Keep in mind that Application Insights clients don't send traces immediately.

Go to http://localhost:5203/ to look at the traces. You need to refresh the page to check for new traces.