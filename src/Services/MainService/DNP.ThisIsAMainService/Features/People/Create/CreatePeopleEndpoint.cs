
using DNP.ThisIsAMainService.Common.SliceEndpoints;
using Microsoft.AspNetCore.Mvc;

namespace DNP.ThisIsAMainService.Features.People.Create;

public class CreatePeopleEndpoint : ISliceEndpoint
{
    public string Route => string.Empty;

    public string FullPrefix { get; private set; } = string.Empty;

    public RouteHandlerBuilder Map(ISliceEndpointGroup group)
    {
        this.FullPrefix = $"{group.FullPrefix()}{this.Route}";

        return group.RouteGroupBuilder.MapPost(this.Route, async (
            [FromBody] CreatePersonPayload payload,
            [FromServices] CreatePeopleCommandHandler handler,
            CancellationToken cancellationToken = default
        ) =>
        {
            var command = new CreatePeopleCommand(payload);
            var result = await handler.Handle(command, cancellationToken);
            return result.ToTypedResult(() => TypedResults.Created());
        })
        .Produces(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status406NotAcceptable)
        .Produces(StatusCodes.Status500InternalServerError);
    }
}