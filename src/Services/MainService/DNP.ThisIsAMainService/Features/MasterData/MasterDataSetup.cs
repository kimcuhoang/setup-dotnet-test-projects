using DNP.ThisIsAMainService.Common.SliceEndpoints;
using DNP.ThisIsAMainService.Features.MasterData.Brands;
using DNP.ThisIsAMainService.Features.MasterData.Brands.Create;

namespace DNP.ThisIsAMainService.Features.MasterData;

public static class MasterDataSetup
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddMasterDataFeature()
        {
            builder.Services
                .AddSingleton<ISliceEndpointGroup, MasterDataEndpointGroup>()
                .AddKeyedSingleton<ISliceEndpointGroup, BrandsEndpointGroup>(nameof(MasterDataEndpointGroup));

            builder.Services
                .AddSingleton<CreateBrandEndpoint>()
                .AddKeyedSingleton<ISliceEndpoint>(nameof(BrandsEndpointGroup), (sp, _) => sp.GetRequiredService<CreateBrandEndpoint>());

            return builder;
        }
    }
}