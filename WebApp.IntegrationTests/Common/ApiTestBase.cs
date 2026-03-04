using Alba;
using Microsoft.AspNetCore.Hosting;

namespace WebApp.IntegrationTests.Common;

public abstract class ApiTestBase(DatabaseFixture databaseFixture) : IAsyncLifetime
{
    protected IAlbaHost AlbaHost { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        var configValues = new Dictionary<string, string?>
        {
            { "ConnectionStrings:Default", databaseFixture.ConnectionString }
        };

        AlbaHost = await Alba.AlbaHost.For<Program>(
            builder => { builder.UseEnvironment("Testing"); },
            ConfigurationOverride.Create(configValues));
    }

    public async Task DisposeAsync()
    {
        await AlbaHost.DisposeAsync();
    }
}