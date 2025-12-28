using System.Net;
using InsightProxy.Application.Parsing;
using InsightProxy.Domain.Parsing;
using InsightProxy.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure();
builder.Services.AddRequestDecompression();

var app = builder.Build();

app.UseRequestDecompression();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var staticAppId = Guid.NewGuid().ToString();

List<FullRawTrace> traces = [];
app.MapGet("/proxy/traces", () => traces);
app.MapGet("/api/profiles/{ProfileGuid}/appId", (string profileGuid, HttpContext context) =>
{
    context.Response.StatusCode = 200;
    context.Response.ContentType = "text/plain; charset=utf-8";
    context.Response.WriteAsync(staticAppId);
});
app.MapPost("/v2/track", async (context) =>
{
    var parser = context.RequestServices.GetRequiredService<ILogStreamParser>();
    if (context.Request.ContentType == "application/x-json-stream")
    {
        var accepted = 0;
        List<ParseTraceResult> results = [];
        await foreach (var trace in parser.ParseStream(context.Request.Body))
        {
            results.Add(trace);
            if (trace.Exception == null)
            {
                accepted++;
            }
        }
        
        traces.AddRange(results.Where(x => x.Trace != null).Select(x => x.Trace!));
        
        context.Response.StatusCode = 200;
        await context.Response.WriteAsJsonAsync(new
        {
            ItemsReceived = results.Count,
            ItemsAccepted = accepted,
            AppId = (string?)null,
            Errors = results
                .Where(x => x.Exception != null)
                .Select(x => x.Exception!.Message)
                .ToList()
        });
    }
    else
    {
        context.Response.StatusCode = (int)HttpStatusCode.UnsupportedMediaType;
        await context.Response.WriteAsJsonAsync(new
        {
            Error = "Only application/x-json-stream is supported"
        });
    }
});

await app.RunAsync();