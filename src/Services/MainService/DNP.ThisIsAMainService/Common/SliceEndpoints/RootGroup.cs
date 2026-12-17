namespace DNP.ThisIsAMainService.Common.SliceEndpoints;

/// <summary>The group at the root of the app, with an empty prefix. Endpoints that belong to no feature use it.</summary>
public sealed class RootGroup : ISliceEndpointGroup
{
    public string Prefix => string.Empty;
}