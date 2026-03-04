using System.Net;
using System.Net.Http.Json;

namespace WebApp.IntegrationTests;

public class UpdateProductTests 
    : ApiTestBase, IClassFixture<CustomWebApplicationFactory>, IClassFixture<DatabaseFixture>
{
    public UpdateProductTests(CustomWebApplicationFactory factory, DatabaseFixture databaseFixture)
        : base(factory, databaseFixture)
    {
    }
    
    // PUT /products/{id} — update existing product
    [Fact]
    public async Task Update_ExistingProduct_ReturnsOkWithUpdatedValues()
    {
        var seeded = await SeedProductAsync("Old Title", 1.00m);
        var update = new Product(seeded.Id, "New Title", 99.99m);

        var resp = await Client.PutAsJsonAsync($"/products/{seeded.Id}", update);

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var product = await resp.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(product);
        Assert.Equal(seeded.Id, product.Id);
        Assert.Equal("New Title", product.Title);
        Assert.Equal(99.99m, product.Price);
    }

    // PUT /products/{id} — non-existent ID → 404
    [Fact]
    public async Task Update_NonExistentId_ReturnsNotFound()
    {
        var update = new Product("does-not-exist", "Title", 10.00m);

        var resp = await Client.PutAsJsonAsync("/products/does-not-exist", update);

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    // PUT /products/{id} — empty title → 400
    [Fact]
    public async Task Update_EmptyTitle_ReturnsBadRequest()
    {
        var seeded = await SeedProductAsync();
        var update = new Product(seeded.Id, "", 10.00m);

        var resp = await Client.PutAsJsonAsync($"/products/{seeded.Id}", update);

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    // PUT /products/{id} — price = 0 → 400
    [Fact]
    public async Task Update_PriceZero_ReturnsBadRequest()
    {
        var seeded = await SeedProductAsync();
        var update = new Product(seeded.Id, "Valid Title", 0m);

        var resp = await Client.PutAsJsonAsync($"/products/{seeded.Id}", update);

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }
}
