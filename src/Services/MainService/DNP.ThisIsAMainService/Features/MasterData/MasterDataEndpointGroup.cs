using DNP.ThisIsAMainService.Common.SliceEndpoints;

namespace DNP.ThisIsAMainService.Features.MasterData;

public class MasterDataEndpointGroup(
    [FromKeyedServices(nameof(MasterDataEndpointGroup))] IEnumerable<ISliceEndpointGroup> endpointGroups
) : ISliceEndpointGroup
{
    public string Prefix => "/tenants/{tenant-code}/master-data";
    public IEnumerable<ISliceEndpointGroup> EndpointGroupChildren => endpointGroups;
    public RouteGroupBuilder RouteGroupBuilder { get; private set; }

    public void Configure(WebApplication app, ISliceEndpointGroup? parent = null)
    {
        this.RouteGroupBuilder = app.MapGroup(this.Prefix);

        foreach(var endpointGroup in endpointGroups)
        {
            endpointGroup.Configure(app, this);
        }
    }
}