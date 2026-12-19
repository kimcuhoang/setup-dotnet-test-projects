namespace DNP.ThisIsAMainService.Features.People.Detail;

public record class GetDetailPersonResponse(
    Guid PersonId,
    string FirstName,
    string LastName,
    string Email
);