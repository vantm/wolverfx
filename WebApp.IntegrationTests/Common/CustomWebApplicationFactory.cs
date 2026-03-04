using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace WebApp.IntegrationTests.Common;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public DatabaseFixture DatabaseFixture { get; set; } = null!;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            if (DatabaseFixture is not { ConnectionString: var connectionString })
            {
                throw new InvalidOperationException(
                    "DatabaseFixture must be provided. You must inject `DatabaseFixture` into `CustomWebApplicationFactory` in your test class constructor.");
            }

            config.AddInMemoryCollection([
                new("ConnectionStrings:Default", connectionString)
            ]);
        });
    }
}