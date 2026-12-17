using DNP.ThisIsAMainService.Infrastructures.EntityFramework;
using DNP.ThisIsAMainService.Infrastructures.GlobalExceptions;
using DNP.ThisIsAMainService.Infrastructures.HealthChecks;
using DNP.ThisIsAMainService.Infrastructures.OpenApi;
using DNP.ThisIsAMainService.Infrastructures.Web;

namespace DNP.ThisIsAMainService.Infrastructures;

public static class InfrastructureSetup
{
    public static WebApplicationBuilder AddInfrastructure(this WebApplicationBuilder builder)
    {
        builder
            .AddOpenApi()
            .AddPersistence()
            .AddGlobalExceptions()
            .AddHealthChecks()
            .AddWeb();

        return builder;
    }

    public static WebApplication UseInfrastructure(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseWeb();
        app.UseCustomHealthChecks().UseOpenApi();

        return app;
    }
}

