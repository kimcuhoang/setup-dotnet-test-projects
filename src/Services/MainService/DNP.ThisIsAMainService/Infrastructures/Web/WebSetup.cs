using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace DNP.ThisIsAMainService.Infrastructures.Web;

internal static class WebSetup
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddWeb()
        {
            builder.Services
                .AddEndpointsApiExplorer()
                .ConfigureHttpJsonOptions(options =>
                {
                    options.SerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
                    options.SerializerOptions.PropertyNameCaseInsensitive = true;
                    options.SerializerOptions.AllowTrailingCommas = true;
                    // Ignore object cycles (prevent infinite reference loops)
                    options.SerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                });

            builder.Services
                .AddControllers()
                .AddJsonOptions(json =>
                {
                    json.JsonSerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
                    json.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                    json.JsonSerializerOptions.AllowTrailingCommas = true;
                    // Ignore object cycles (prevent infinite reference loops)
                    json.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                });

            builder.Services
                .AddHttpLogging(options =>
                {
                    options.CombineLogs = true;
                    options.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.All;
                })
                .AddProblemDetails(options =>
                {
                    options.CustomizeProblemDetails = context =>
                    {
                        context.ProblemDetails.Extensions.TryAdd("requestId", context.HttpContext.TraceIdentifier);
                        context.ProblemDetails.Extensions.TryAdd("traceId", Activity.Current?.Id ?? context.HttpContext.TraceIdentifier);
                    };
                });

            return builder;
        }
    }

    extension(WebApplication app)
    {
        public WebApplication UseWeb()
        {
            app.UseExceptionHandler().UseHttpLogging();
            return app;
        }
    }
}