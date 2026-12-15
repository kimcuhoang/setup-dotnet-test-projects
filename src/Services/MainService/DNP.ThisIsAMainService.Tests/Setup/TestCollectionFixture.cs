using DNP.ThisIsAMainService.Tests.Setup.TestContainerBuilders;

namespace DNP.ThisIsAMainService.Tests.Setup;

public class TestCollectionFixture : IAsyncLifetime
{
    private readonly string _uniqueName = Guid.CreateVersion7().ToString("N");
    public WebApplicationFactory WebApplicationFactory { get; private set; } = default!;
    private List<ITestContainerBuilder> _containers = [];
    private readonly ITestOutputHelper? _testOutputHelper = TestContext.Current.TestOutputHelper;
    private readonly CancellationToken _cancellationToken = TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        this._containers =
        [
            new MsSqlServerContainerBuilder(this._uniqueName, "ConnectionStrings:Default")
        ];

        await Task.WhenAll(this._containers.Select(container => container.StartAsync(this._cancellationToken)));

        this.WebApplicationFactory = new WebApplicationFactory(
            configureConfiguration: configurationBuilder =>
            {
                foreach (var container in this._containers.OfType<IHasConnectionString>())
                {
                    container.ConfigureConnectionString(configurationBuilder);
                    this._testOutputHelper?.WriteLine(container.ConnectionString);
                }
            }
        );
    }

    public async ValueTask DisposeAsync()
    {
        await this.WebApplicationFactory.DisposeAsync();
        await Task.WhenAll(this._containers.Select(container => container.StopAsync(this._cancellationToken)));
        GC.SuppressFinalize(this);
    }
}