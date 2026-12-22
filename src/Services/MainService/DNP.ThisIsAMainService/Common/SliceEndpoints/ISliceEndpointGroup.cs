namespace DNP.ThisIsAMainService.Common.SliceEndpoints;

public interface ISliceEndpointGroup
{
    ISliceEndpointGroup? Parent => null;
    IEnumerable<ISliceEndpointGroup> EndpointGroupChildren => Array.Empty<ISliceEndpointGroup>();
    IEnumerable<ISliceEndpoint> Endpoints => Array.Empty<ISliceEndpoint>();
    RouteGroupBuilder RouteGroupBuilder { get; }

    string Prefix { get; }
    string FullPrefix() => Parent is { } parent ? $"{parent.FullPrefix()}{Prefix}" : Prefix;

    void Configure(WebApplication app, ISliceEndpointGroup? parent = null);
}