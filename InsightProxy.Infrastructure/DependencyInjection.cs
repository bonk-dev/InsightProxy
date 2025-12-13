using InsightProxy.Application.Parsing;
using InsightProxy.Infrastructure.Parsing;
using Microsoft.Extensions.DependencyInjection;

namespace InsightProxy.Infrastructure;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddInfrastructure() =>
            services
                .AddSingleton<ILogStreamParser, JsonLogStreamParser>()
                .AddSingleton<IJsonTraceParser, JsonTraceParser>();
    }
}