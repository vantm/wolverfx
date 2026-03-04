using System.Net;
using System.Net.Http.Json;

namespace WebApp.IntegrationTests;

public class GetProductByIdTests
    : ApiTestBase, IClassFixture<CustomWebApplicationFactory>, IClassFixture<DatabaseFixture>
{
    public GetProductByIdTests(CustomWebApplicationFactory factory, DatabaseFixture databaseFixture)
        : base(factory, databaseFixture)
    {
    }

    // GET /products/{id} — existing product
    [Fact]
    public async Task GetById_ExistingProduct_ReturnsOkWithProduct()
    {
        var seeded = await SeedProductAsync("Widget", 4.99m);

        var resp = await Client.GetAsync($"/products/{seeded.Id}");

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var product = await resp.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(product);
        Assert.Equal(seeded.Id, product.Id);
        Assert.Equal("Widget", product.Title);
        Assert.Equal(4.99m, product.Price);
    }

    // GET /products/{id} — non-existent ID
    [Fact]
    public async Task GetById_NonExistentId_ReturnsNotFound()
    {
        var resp = await Client.GetAsync("/products/does-not-exist");

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }
}