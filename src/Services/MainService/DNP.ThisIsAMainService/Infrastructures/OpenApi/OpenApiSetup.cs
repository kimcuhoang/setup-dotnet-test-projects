using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

namespace DNP.ThisIsAMainService.Infrastructures.OpenApi;

public static class OpenApiSetup
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddOpenApi()
        {
            builder.Services
                .AddEndpointsApiExplorer()
                .AddOpenApi()
                .AddOptions<OpenApiOptions>()
                .BindConfiguration(nameof(OpenApiOptions))
                .ValidateOnStart();

            return builder;
        }
    }

    extension(WebApplication app)
    {
        public WebApplication UseOpenApi()
        {
            var openApiOptions = app.Services.GetRequiredService<IOptions<OpenApiOptions>>().Value;
            
            if (openApiOptions.Enabled)
            {
                app.MapOpenApi();
                app.MapScalarApiReference(openApiOptions.Path);
            }
            
            return app;
        }
    }
}