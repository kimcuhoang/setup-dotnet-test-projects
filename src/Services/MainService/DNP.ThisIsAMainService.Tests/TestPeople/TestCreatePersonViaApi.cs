using DNP.ThisIsAMainService.Features.People.Create;

using Microsoft.AspNetCore.Mvc;

namespace DNP.ThisIsAMainService.Tests.TestPeople;

public class TestCreatePersonViaApi(TestCollectionFixture collectionFixture, ITestOutputHelper testOutputHelper) : TestClassBase(collectionFixture, testOutputHelper)
{
    private ISliceEndpoint Endpoint => this.ScopeServiceProvider.GetRequiredService<CreatePeopleEndpoint>();

    [Fact]
    public async Task CreatePersonSuccessfully()
    {
        var payload = new CreatePersonPayload("Success");
        var httpClient = this.WebApplicationFactory.CreateClient();

        var response = await httpClient.PostAsJsonAsync(this.Endpoint.GetUrl(), payload, this.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Fact]
    public async Task FailDueToNotAcceptable()
    {
        var payload = new CreatePersonPayload("DUPLICATE");
        var httpClient = this.WebApplicationFactory.CreateClient();

        var response = await httpClient.PostAsJsonAsync(this.Endpoint.GetUrl(), payload, this.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.NotAcceptable);
    }

    [Fact]
    public async Task FailDueToExpectedException()
    {
        var payload = new CreatePersonPayload("EXCEPTION");
        var httpClient = this.WebApplicationFactory.CreateClient();

        var response = await httpClient.PostAsJsonAsync(this.Endpoint.GetUrl(), payload, this.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);

        var problemDetail = await response.Content.ReadFromJsonAsync<ProblemDetails>(this.CancellationToken);
        problemDetail.ShouldNotBeNull();
    }
}