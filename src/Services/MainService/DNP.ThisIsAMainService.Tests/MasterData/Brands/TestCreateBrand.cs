using DNP.ThisIsAMainService.Features.MasterData.Brands.Create;

namespace DNP.ThisIsAMainService.Tests.MasterData.Brands;

public class TestCreateBrand(TestCollectionFixture collectionFixture, ITestOutputHelper testOutputHelper) : TestClassBase(collectionFixture, testOutputHelper)
{
    private ISliceEndpoint Endpoint => this.ScopeServiceProvider.GetRequiredService<CreateBrandEndpoint>();

    [Fact]
    public async Task CreateBrandReturnStatusCode201()
    {
        var tenantCode = this.Faker.Random.String2(length: 5);

        using var client = this.WebApplicationFactory.CreateClient();
        using var response = await client.PostAsync(this.Endpoint.GetUrl(tenantCode), null, this.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var content = await response.Content.ReadFromJsonAsync<string>(this.CancellationToken);

        content.ShouldBe(tenantCode);
    }
}