using DNP.ThisIsAMainService.Common.SliceEndpoints;

namespace DNP.ThisIsAMainService.Features.MasterData.Brands;

public class BrandsEndpointGroup(
    [FromKeyedServices(nameof(BrandsEndpointGroup))] IEnumerable<ISliceEndpoint> endpoints
) : ISliceEndpointGroup
{
    public ISliceEndpointGroup? Parent { get; private set; } = null;
    public IEnumerable<ISliceEndpoint> Endpoints => endpoints;
    public string Prefix => "/brands";

    public RouteGroupBuilder RouteGroupBuilder { get; private set; }

    public void Configure(WebApplication app, ISliceEndpointGroup? parent = null)
    {
        this.Parent = parent;
        this.RouteGroupBuilder = this.Parent.RouteGroupBuilder!.MapGroup(this.Prefix);

        foreach (var endpoint in endpoints)
        {
            endpoint.Map(this);
        }
    }
}
