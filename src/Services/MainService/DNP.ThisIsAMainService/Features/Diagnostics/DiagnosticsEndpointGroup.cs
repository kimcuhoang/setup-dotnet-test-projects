using DNP.ThisIsAMainService.Common.SliceEndpoints;

namespace DNP.ThisIsAMainService.Features.Diagnostics;

public sealed class DiagnosticsEndpointGroup(
    [FromKeyedServices(nameof(DiagnosticsEndpointGroup))] IEnumerable<ISliceEndpoint> endpoints
) : ISliceEndpointGroup
{
    public string Prefix => "/diagnostics";

    public IEnumerable<ISliceEndpoint> Endpoints => endpoints;

    public RouteGroupBuilder RouteGroupBuilder { get; private set; }

    public void Configure(WebApplication app, ISliceEndpointGroup? parent = null)
    {
        this.RouteGroupBuilder = app.MapGroup(Prefix);

        foreach (var endpoint in endpoints)
        {
            endpoint.Map(this);
        }
    }
}