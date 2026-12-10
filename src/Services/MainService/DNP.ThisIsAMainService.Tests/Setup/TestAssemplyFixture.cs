using DNP.ThisIsAMainService.Tests.Setup.TestContainerBuilders;

namespace DNP.ThisIsAMainService.Tests.Setup;

public class TestAssemblyFixture : IAsyncLifetime
{
    private readonly string _uniqueName = Guid.CreateVersion7().ToString("N");
    private readonly CancellationToken _cancellationToken = TestContext.Current.CancellationToken;
    private List<ITestContainerBuilder> _containers = [];
    public IEnumerable<ITestContainerBuilder> Containers => this._containers;


    public async ValueTask InitializeAsync()
    {
        this._containers =
        [
            new MsSqlServerContainerBuilder(this._uniqueName, "ConnectionStrings:Default")
        ];

        await Task.WhenAll(this._containers.Select(container => container.StartAsync(this._cancellationToken)));
    }

    public async ValueTask DisposeAsync()
    {
        await Task.WhenAll(this._containers.Select(container => container.StopAsync(this._cancellationToken)));
        GC.SuppressFinalize(this);
    }
}