using DNP.ThisIsAMainService.Common.SliceEndpoints;
using DNP.ThisIsAMainService.Features.Diagnostics;
using DNP.ThisIsAMainService.Features.MasterData;
using DNP.ThisIsAMainService.Features.People;

namespace DNP.ThisIsAMainService.Features;

public static class FeaturesSetup
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddFeatures()
        {
            builder
                .AddPeopleFeature()
                .AddDiagnosticsFeature()
                .AddMasterDataFeature();

            return builder;
        }
    }

    extension(WebApplication app)
    {
        public WebApplication UseFeatures()
        {
            app.MapControllers();

            app.Services
                .GetRequiredService<IEnumerable<ISliceEndpointGroup>>()
                .ToList().ForEach(group => group.Configure(app));

            return app;
        }
    }
}