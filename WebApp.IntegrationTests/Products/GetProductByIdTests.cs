using System.Net;
using System.Net.Http.Json;
using WebApp.IntegrationTests.Common;
using WebApp.Products;
using WebApp.Products.Models;

namespace WebApp.IntegrationTests.Products;

[Collection("Database")]
public class GetProductByIdTests : ProductApiTestBase, IClassFixture<CustomWebApplicationFactory>
{
    public GetProductByIdTests(CustomWebApplicationFactory factory, DatabaseFixture databaseFixture)
        : base(factory, databaseFixture)
    {
    }

    [Fact]
    public async Task GetById_ExistingProduct_ReturnsOkWithProduct()
    {
        // Arrange
        var seeded = await SeedProductAsync("Widget", 4.99m);

        // Act
        var resp = await Client.GetAsync($"/products/{seeded.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var product = await resp.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(product);
        Assert.Equal(seeded.Id, product.Id);
        Assert.Equal("Widget", product.Title);
        Assert.Equal(4.99m, product.Price);
    }

    [Fact]
    public async Task GetById_NonExistentId_ReturnsNotFound()
    {
        // Arrange — no seeding; using a known-absent ID

        // Act
        var resp = await Client.GetAsync("/products/does-not-exist");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }
}
