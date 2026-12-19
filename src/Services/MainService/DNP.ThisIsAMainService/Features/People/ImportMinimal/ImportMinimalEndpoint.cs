using DNP.ThisIsAMainService.Common.SliceEndpoints;
using Microsoft.AspNetCore.Mvc;

namespace DNP.ThisIsAMainService.Features.People.ImportMinimal;

public class ImportMinimalEndpoint : ISliceEndpoint
{
    public string Route => "/import-minimal";

    public string FullPrefix { get; private set; } = string.Empty;

    public RouteHandlerBuilder Map(ISliceEndpointGroup group)
    {
        this.FullPrefix = $"{group.FullPrefix()}{this.Route}";

        return group.RouteGroupBuilder.MapPost(this.Route, async (
            [AsParameters] ImportMinimalPayload payload,
            [FromServices] ImportMinimalHandler handler,
            CancellationToken cancellationToken = default
        ) =>
        {
            var result = await handler.Handle(payload, cancellationToken);
            return result.ToTypedResult(value => TypedResults.Ok(value));
        })
        .Produces<List<ImportMinimalPersonModel>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status406NotAcceptable)
        .Produces(StatusCodes.Status500InternalServerError)
        .DisableAntiforgery();
    }
}