using DNP.ThisIsAMainService.Common.SliceEndpoints;

namespace DNP.ThisIsAMainService.Features.Diagnostics;

public sealed class DiagnosticsEndpointGroup : ISliceEndpointGroup
{
    public string Prefix => "/diagnostics";

    public void Configure(RouteGroupBuilder group) => group.AllowAnonymous();
}