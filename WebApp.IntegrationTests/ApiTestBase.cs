using System.Net.Http.Json;

namespace WebApp.IntegrationTests;

public abstract class ApiTestBase
{
    private readonly CustomWebApplicationFactory _factory;
    
    protected HttpClient Client { get; }
    

    /// <summary>
    /// Base class for all product API test classes.
    /// Each subclass gets its own DatabaseFixture + CustomWebApplicationFactory
    /// for full DB isolation between test groups.
    /// </summary>
    protected ApiTestBase(CustomWebApplicationFactory factory, DatabaseFixture databaseFixture)
    {
        _factory = factory;
        _factory.DatabaseFixture = databaseFixture;
        
        Client =  _factory.CreateClient();
    }

    /// <summary>Seeds a product via POST and returns the created Product.</summary>
    protected async Task<Product> SeedProductAsync(string title = "Test Product", decimal price = 9.99m)
    {
        var resp = await Client.PostAsJsonAsync("/products", new NewProduct(title, price));
        resp.EnsureSuccessStatusCode();
        var product = await resp.Content.ReadFromJsonAsync<Product>();
        return product!;
    }
}