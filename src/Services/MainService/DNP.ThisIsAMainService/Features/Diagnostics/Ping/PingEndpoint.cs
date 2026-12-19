using DNP.ThisIsAMainService.Common.SliceEndpoints;

namespace DNP.ThisIsAMainService.Features.Diagnostics.Ping;

public sealed class PingEndpoint : ISliceEndpoint
{
    public string Route => "/ping";

    public string FullPrefix { get; private set; }

    public RouteHandlerBuilder Map(ISliceEndpointGroup group)
    {
        this.FullPrefix = $"{group.FullPrefix()}{this.Route}";

        return group.RouteGroupBuilder.MapGet(this.Route, async (PingHandler handler, CancellationToken cancellationToken) =>
        {
            var result = await handler.Handle(new PingRequest(), cancellationToken);
            return result.ToTypedResult(value => TypedResults.Ok(value));
        });
    }

}