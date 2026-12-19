namespace DNP.ThisIsAMainService.Common.SliceEndpoints;

public interface ISliceEndpointGroup
{
    ISliceEndpointGroup? Parent => null;

    string Prefix { get; }

    string FullPrefix() => Parent is { } parent ? $"{parent.FullPrefix()}{Prefix}" : Prefix;

    RouteGroupBuilder RouteGroupBuilder { get; }

    void Configure(WebApplication app, ISliceEndpointGroup? parent = null);
}