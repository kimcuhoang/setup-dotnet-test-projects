using DNP.ThisIsAMainService.Features.People.Detail;

namespace DNP.ThisIsAMainService.Tests.TestPeople;

public class TestGetDetailPerson(TestCollectionFixture collectionFixture, ITestOutputHelper testOutputHelper) : TestClassBase(collectionFixture, testOutputHelper)
{
    private ISliceEndpoint Endpoint => this.ScopeServiceProvider.GetRequiredService<GetDetailPersonEndpoint>();

    [Fact]
    public async Task GetDetailPersonSuccessfully()
    {
        var personId = Guid.CreateVersion7();

        using var client = this.WebApplicationFactory.CreateClient();
        using var response = await client.GetAsync(this.Endpoint.GetUrl(personId), this.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        
        var person = await response.Content.ReadFromJsonAsync<GetDetailPersonResponse>(this.CancellationToken);
        person.ShouldNotBeNull();
        person.PersonId.ShouldBe(personId);

    }
}