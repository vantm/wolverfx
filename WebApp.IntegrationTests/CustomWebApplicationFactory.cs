using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace WebApp.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public DatabaseFixture DatabaseFixture { get; set; } = null!;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection([
                new("ConnectionStrings:Default", DatabaseFixture.ConnectionString)
            ]);
        });
    }
}