using System.Net;
using System.Net.Http.Json;

namespace WebApp.IntegrationTests;

public class GetProductsTests 
    : ApiTestBase, IClassFixture<CustomWebApplicationFactory>, IClassFixture<DatabaseFixture>
{
    public GetProductsTests(CustomWebApplicationFactory factory, DatabaseFixture databaseFixture)
        : base(factory, databaseFixture)
    {
    }
    
    // GET /products — empty DB
    [Fact]
    public async Task GetAll_EmptyDatabase_ReturnsOkWithEmptyArray()
    {
        var resp = await Client.GetAsync("/products");

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var products = await resp.Content.ReadFromJsonAsync<Product[]>();
        Assert.NotNull(products);
        Assert.Empty(products);
    }

    // GET /products — after seeding
    [Fact]
    public async Task GetAll_AfterSeedingTwoProducts_ReturnsBothProducts()
    {
        var a = await SeedProductAsync("Alpha", 1.00m);
        var b = await SeedProductAsync("Beta", 2.00m);

        var resp = await Client.GetAsync("/products");

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var products = await resp.Content.ReadFromJsonAsync<Product[]>();
        Assert.NotNull(products);
        Assert.Contains(products, p => p.Id == a.Id && p.Title == "Alpha");
        Assert.Contains(products, p => p.Id == b.Id && p.Title == "Beta");
    }
}
