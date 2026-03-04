using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace WebApp.IntegrationTests.Common;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public DatabaseFixture DatabaseFixture { get; set; } = null!;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureHostConfiguration(config =>
        {
            config.AddInMemoryCollection([
                new("ConnectionStrings:Default", GetConnectionStringOrThrowError())
            ]);
        });

        return base.CreateHost(builder);
    }

    private string GetConnectionStringOrThrowError()
    {
        if (DatabaseFixture is not { ConnectionString: var connectionString })
        {
            throw new InvalidOperationException(
                "DatabaseFixture must be provided. You must inject `DatabaseFixture` into `CustomWebApplicationFactory` in your test class constructor.");
        }

        return connectionString;
    }
}