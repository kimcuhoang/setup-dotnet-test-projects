using DNP.ThisIsAMainService.Common.SliceResults;

namespace DNP.ThisIsAMainService.Features.People.Detail;

public sealed class GetDetailPersonHandler
{
    public SliceResult<GetDetailPersonResponse> Handle(GetDetailPersonRequest request)
    {
        return SliceResult<GetDetailPersonResponse>.Success(
            new GetDetailPersonResponse(
                PersonId: request.PersonId,
                FirstName: "John",
                LastName: "Doe",
            Email: "john.doe@example.com"
        ));
    }
}