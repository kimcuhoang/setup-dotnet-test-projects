namespace DNP.ThisIsAMainService.Common.SliceEndpoints;

public interface ISliceEndpoint
{
    string Route { get; }

    string FullPrefix { get; }

    RouteHandlerBuilder Map(ISliceEndpointGroup group);

    string GetUrl(params object[] args) => SliceUrl.For(this.FullPrefix, args);
}