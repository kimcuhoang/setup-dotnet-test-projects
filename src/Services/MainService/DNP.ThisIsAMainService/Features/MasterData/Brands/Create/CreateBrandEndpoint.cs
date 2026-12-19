using DNP.ThisIsAMainService.Common.SliceEndpoints;
using Microsoft.AspNetCore.Mvc;

namespace DNP.ThisIsAMainService.Features.MasterData.Brands.Create;

public sealed class CreateBrandEndpoint : ISliceEndpoint
{
    public string Route => string.Empty;

    public string FullPrefix { get; private set; }

    public RouteHandlerBuilder Map(ISliceEndpointGroup group)
    {
        this.FullPrefix = $"{group.FullPrefix()}{this.Route}";

        return group.RouteGroupBuilder.MapPost(this.Route, (
            [FromRoute(Name = "tenant-code")] string tenantCode
        ) =>
        {
            return TypedResults.Created((string?)null, tenantCode);
        })
        .Produces<string>(StatusCodes.Status201Created);
    }
}