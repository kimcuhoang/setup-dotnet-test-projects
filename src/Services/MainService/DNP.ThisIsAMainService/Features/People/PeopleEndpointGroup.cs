using DNP.ThisIsAMainService.Common.SliceEndpoints;

namespace DNP.ThisIsAMainService.Features.People;

public sealed class PeopleEndpointGroup(
    [FromKeyedServices(nameof(PeopleEndpointGroup))] IEnumerable<ISliceEndpoint> endpoints
) : ISliceEndpointGroup
{
    public string Prefix => "/people";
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