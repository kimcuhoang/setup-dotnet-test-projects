namespace DNP.ThisIsAMainService.Common.SliceEndpoints;

public interface ISliceEndpointGroup
{
    ISliceEndpointGroup? Parent => null;
    RouteGroupBuilder RouteGroupBuilder { get; }

    string Prefix { get; }
    string FullPrefix() => Parent is { } parent ? $"{parent.FullPrefix()}{Prefix}" : Prefix;

    void Configure(WebApplication app, ISliceEndpointGroup? parent = null);
}