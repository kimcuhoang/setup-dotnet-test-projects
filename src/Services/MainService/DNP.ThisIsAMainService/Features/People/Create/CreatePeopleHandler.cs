using DNP.ThisIsAMainService.Common.ResultPattern;

namespace DNP.ThisIsAMainService.Features.People.Create;


public record CreatePersonPayload(string Name);

public class CreatePeopleCommand(CreatePersonPayload payload)
{
    public CreatePersonPayload Payload { get; } = payload;
}

internal class CreatePeopleCommandHandler()
{
    public async Task<SliceResult> Handle(CreatePeopleCommand command, CancellationToken cancellationToken = default)
    {
        var payload = command.Payload;

        await Task.Yield();

        if (payload.Name.Contains("DUPLICATE", StringComparison.OrdinalIgnoreCase))
        {
            return SliceResult.Failure(Reason.NotAcceptable(message: "This user's name is being used"));
        }

        if (payload.Name.Contains("EXCEPTION", StringComparison.OrdinalIgnoreCase))
        {
            throw new Exception("This is expected exception");
        }

        return SliceResult.Success();
    }
}