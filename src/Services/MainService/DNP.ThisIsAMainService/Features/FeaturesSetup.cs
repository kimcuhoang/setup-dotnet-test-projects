using DNP.ThisIsAMainService.Features.People;

namespace DNP.ThisIsAMainService.Features;

public static class FeaturesSetup
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddFeatures()
        {
            builder.AddPeopleFeature();
            return builder;
        }
    }

    extension(WebApplication app)
    {
        public WebApplication UseFeatures()
        {
            app.MapControllers();
            app.MapPeopleEndpoints();
            return app;
        }
    }
}