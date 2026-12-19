using DNP.ThisIsAMainService.Common.SliceEndpoints;
using DNP.ThisIsAMainService.Features.Diagnostics.Ping;

namespace DNP.ThisIsAMainService.Features.Diagnostics;

public static class DiagnosticsSetup
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddDiagnosticsFeature()
        {
            builder.Services
                .AddSingleton<ISliceEndpointGroup, DiagnosticsEndpointGroup>()
                .AddSingleton<PingEndpoint>()
                .AddKeyedSingleton<ISliceEndpoint>(nameof(DiagnosticsEndpointGroup), (sp, _) => sp.GetRequiredService<PingEndpoint>());

            builder.Services
                .AddTransient<PingHandler>();

            return builder;
        }
    }
}