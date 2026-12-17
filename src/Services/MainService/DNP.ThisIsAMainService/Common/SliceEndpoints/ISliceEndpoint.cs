namespace DNP.ThisIsAMainService.Common.SliceEndpoints;

public interface ISliceEndpoint
{
    /// <summary>The route, relative to the group.</summary>
    string Route { get; }

    /// <summary>The type of the group this endpoint is mapped in.</summary>
    Type GroupType { get; }

    /// <summary>Maps the route inside the group's builder and returns it.</summary>
    RouteHandlerBuilder Map(IEndpointRouteBuilder group);
}

public interface ISliceEndpoint<TGroup> : ISliceEndpoint where TGroup : ISliceEndpointGroup
{
    Type ISliceEndpoint.GroupType => typeof(TGroup);
}