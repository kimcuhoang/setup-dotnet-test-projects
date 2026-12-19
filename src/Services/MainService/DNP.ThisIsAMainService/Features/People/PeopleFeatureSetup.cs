using DNP.ThisIsAMainService.Common.SliceEndpoints;
using DNP.ThisIsAMainService.Features.People.Create;
using DNP.ThisIsAMainService.Features.People.Detail;
using DNP.ThisIsAMainService.Features.People.ImportMinimal;

namespace DNP.ThisIsAMainService.Features.People;

public static class PeopleFeatureSetup
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddPeopleFeature()
        {
            builder.Services
                .AddSingleton<ISliceEndpointGroup, PeopleEndpointGroup>()
                .AddSingleton<CreatePeopleEndpoint>()
                .AddKeyedSingleton<ISliceEndpoint>(nameof(PeopleEndpointGroup), (sp, _) => sp.GetRequiredService<CreatePeopleEndpoint>())
                .AddSingleton<ImportMinimalEndpoint>()
                .AddKeyedSingleton<ISliceEndpoint>(nameof(PeopleEndpointGroup), (sp, _) => sp.GetRequiredService<ImportMinimalEndpoint>())
                .AddSingleton<GetDetailPersonEndpoint>()
                .AddKeyedSingleton<ISliceEndpoint>(nameof(PeopleEndpointGroup), (sp, _) => sp.GetRequiredService<GetDetailPersonEndpoint>());

            builder.Services
                .AddTransient<CreatePeopleCommandHandler>()
                .AddTransient<ImportMinimalHandler>()
                .AddTransient<GetDetailPersonHandler>();

            return builder;
        }
    }
}