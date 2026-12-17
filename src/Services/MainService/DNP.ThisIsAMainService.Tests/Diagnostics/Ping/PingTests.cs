using DNP.ThisIsAMainService.Common.SliceEndpoints;
using DNP.ThisIsAMainService.Features.Diagnostics.Ping;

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
        var endpoint = ScopeServiceProvider.GetRequiredService<PingEndpoint>();
        using var client = WebApplicationFactory.CreateClient();

        var response = await client.GetAsync(endpoint.Url, CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (response.Content.Headers.ContentType?.MediaType).ShouldBe("application/json");
        (await response.Content.ReadFromJsonAsync<string>(CancellationToken)).ShouldBe("pong");
    }

    // [Fact]
    // public async Task OpenApiDocumentDescribesPingAs200String()
    // {
    //     var endpoint = ScopeServiceProvider.GetRequiredService<PingEndpoint>();
    //     using var client = WebApplicationFactory.CreateClient();

    //     var response = await client.GetAsync(DocumentPath, CancellationToken);

    //     response.StatusCode.ShouldBe(HttpStatusCode.OK);
    //     using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(CancellationToken));
    //     var schema = document.RootElement
    //         .GetProperty("paths").GetProperty(endpoint.Url).GetProperty("get")
    //         .GetProperty("responses").GetProperty("200")
    //         .GetProperty("content").GetProperty("application/json")
    //         .GetProperty("schema");

    //     schema.GetProperty("type").GetString().ShouldBe("string");
    // }

    private sealed class TestGroup(string prefix, ISliceEndpointGroup parent) : ISliceEndpointGroup
    {
        public ISliceEndpointGroup Parent => parent;
        public string Prefix => prefix;
    }
}