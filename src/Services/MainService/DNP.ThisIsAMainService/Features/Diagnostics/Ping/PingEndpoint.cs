using DNP.ThisIsAMainService.Common.SliceEndpoints;

namespace DNP.ThisIsAMainService.Features.Diagnostics.Ping;

public sealed class PingEndpoint(DiagnosticsEndpointGroup group) : ISliceEndpoint<DiagnosticsEndpointGroup>
{
    public string Route => "/ping";

    public string Url => SliceUrl.For(((ISliceEndpointGroup)group).FullPrefix() + Route);

    public RouteHandlerBuilder Map(IEndpointRouteBuilder group)
    {
        return group.MapGet(Route, async (CancellationToken cancellationToken) =>
        {
            var handler = new PingHandler();
            var result = await handler.Handle(new PingRequest(), cancellationToken);
            return result.ToTypedResult(value => TypedResults.Ok(value));
        });
    }
}