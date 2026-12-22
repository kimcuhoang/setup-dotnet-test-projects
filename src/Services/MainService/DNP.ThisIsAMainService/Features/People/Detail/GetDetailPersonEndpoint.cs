using DNP.ThisIsAMainService.Common.SliceEndpoints;

namespace DNP.ThisIsAMainService.Features.People.Detail;

public sealed class GetDetailPersonEndpoint : ISliceEndpoint
{
    public string Route => "/{personId:guid}/detail";

    public string FullPrefix { get; private set; }

        public RouteHandlerBuilder Map(ISliceEndpointGroup group)
    {
        this.FullPrefix = $"{group.FullPrefix()}{this.Route}";

        return group.RouteGroupBuilder.MapGet(this.Route, (Guid personId, GetDetailPersonHandler handler) =>
        {
            var request = new GetDetailPersonRequest(personId);
            var response = handler.Handle(request);
            return response.ToTypedResult(value => TypedResults.Ok(value));
        })
        .Produces<GetDetailPersonResponse>(StatusCodes.Status200OK)
        .WithName("GetDetailPerson");
    }
}