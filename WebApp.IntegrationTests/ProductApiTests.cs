using System.Net;
using System.Net.Http.Json;

namespace WebApp.IntegrationTests;

[Collection("Database")]
public class ProductApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ProductApiTests(CustomWebApplicationFactory factory, DatabaseFixture databaseFixture)
    {
        _factory = factory;
        _factory.DatabaseFixture = databaseFixture;
    }

    [Fact]
    public async Task TestGetProducts()
    {
        var client = _factory.CreateClient();
        var resp = await client.GetAsync("products");

        resp.EnsureSuccessStatusCode();

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
    }

    [Fact]
    public async Task TestCreateProduct()
    {
        var client = _factory.CreateClient();
        var body = new NewProduct("Sample Product", 9.99m);
        var resp = await client.PostAsJsonAsync("products", body);

        resp.EnsureSuccessStatusCode();

        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
    }
}