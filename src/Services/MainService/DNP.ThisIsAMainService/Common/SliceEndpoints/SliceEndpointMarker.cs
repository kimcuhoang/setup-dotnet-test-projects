namespace DNP.ThisIsAMainService.Common.SliceEndpoints;

/// <summary>Metadata on a route that names the endpoint class that mapped it.</summary>
/// <param name="EndpointType">The endpoint class.</param>
public sealed record SliceEndpointMarker(Type EndpointType);