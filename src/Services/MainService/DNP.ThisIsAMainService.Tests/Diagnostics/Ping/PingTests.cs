using DNP.ThisIsAMainService.Features.Diagnostics.Ping;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace DNP.ThisIsAMainService.Tests.Diagnostics.Ping;

public sealed class PingTests(TestCollectionFixture collectionFixture, ITestOutputHelper testOutputHelper)
    : TestClassBase(collectionFixture, testOutputHelper)
{
    private const string DocumentPath = "/openapi/v1.json";

    [Fact]
    public void FullPrefixJoinsNestedGroupsFromRoot()
    {
        ISliceEndpointGroup group = new TestGroup("/child", new TestGroup("/parent", new RootGroup()));

        group.FullPrefix().ShouldBe("/parent/child");
    }

    [Fact]
    public async Task PingAnswers200WithPongAsJson()
    {
        ISliceEndpoint endpoint = ScopeServiceProvider.GetRequiredService<PingEndpoint>();
        using var client = WebApplicationFactory.CreateClient();

        var response = await client.GetAsync(endpoint.GetUrl(), CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (response.Content.Headers.ContentType?.MediaType).ShouldBe("application/json");
        (await response.Content.ReadFromJsonAsync<string>(CancellationToken)).ShouldBe("pong");
    }

    private sealed class TestGroup(string prefix, ISliceEndpointGroup parent) : ISliceEndpointGroup
    {
        public ISliceEndpointGroup Parent => parent;
        public string Prefix => prefix;

        public RouteGroupBuilder RouteGroupBuilder { get; private set; }

        public void Configure(WebApplication app, ISliceEndpointGroup? parent = null)
        {
            this.RouteGroupBuilder = app.MapGroup(Prefix);
        }
    }

    private sealed class RootGroup : ISliceEndpointGroup
    {
        public string Prefix => string.Empty;

        public RouteGroupBuilder RouteGroupBuilder { get; private set; }

        public void Configure(WebApplication app, ISliceEndpointGroup? parent = null)
        {
            this.RouteGroupBuilder = app.MapGroup(Prefix);
        }
    }
}