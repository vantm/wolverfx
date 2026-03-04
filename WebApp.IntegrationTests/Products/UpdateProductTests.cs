using System.Net;
using System.Net.Http.Json;
using WebApp.IntegrationTests.Common;
using WebApp.Products;
using WebApp.Products.Models;

namespace WebApp.IntegrationTests.Products;

[Collection("Database")]
public class UpdateProductTests : ProductApiTestBase, IClassFixture<CustomWebApplicationFactory>
{
    public UpdateProductTests(CustomWebApplicationFactory factory, DatabaseFixture databaseFixture)
        : base(factory, databaseFixture)
    {
    }

    [Fact]
    public async Task Update_ExistingProduct_ReturnsOkWithUpdatedValues()
    {
        // Arrange
        var seeded = await SeedProductAsync("Old Title", 1.00m);
        var update = Product.Create(seeded.Id, "New Title", 99.99m);

        // Act
        var resp = await Client.PutAsJsonAsync($"/products/{seeded.Id}", update);

        // Assert
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var product = await resp.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(product);
        Assert.Equal(seeded.Id, product.Id);
        Assert.Equal("New Title", product.Title);
        Assert.Equal(99.99m, product.Price);
    }

    [Fact]
    public async Task Update_NonExistentId_ReturnsNotFound()
    {
        // Arrange
        var update = Product.NewProduct("Title", 10.00m);

        // Act
        var resp = await Client.PutAsJsonAsync("/products/does-not-exist", update);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    [Fact]
    public async Task Update_EmptyTitle_ReturnsBadRequest()
    {
        // Arrange
        var seeded = await SeedProductAsync();
        var update = Product.Create(seeded.Id, "", 10.00m);

        // Act
        var resp = await Client.PutAsJsonAsync($"/products/{seeded.Id}", update);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Update_PriceZero_ReturnsBadRequest()
    {
        // Arrange
        var seeded = await SeedProductAsync();
        var update = Product.Create(seeded.Id, "Valid Title", 0m);

        // Act
        var resp = await Client.PutAsJsonAsync($"/products/{seeded.Id}", update);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }
}