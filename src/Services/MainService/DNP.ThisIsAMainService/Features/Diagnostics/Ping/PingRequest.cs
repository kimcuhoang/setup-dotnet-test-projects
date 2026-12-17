using DNP.ThisIsAMainService.Common.SliceResults;

namespace DNP.ThisIsAMainService.Features.Diagnostics.Ping;

public record PingRequest;

public class PingHandler
{
    public Task<SliceResult<string>> Handle(PingRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(SliceResult<string>.Success("pong"));
    }
}