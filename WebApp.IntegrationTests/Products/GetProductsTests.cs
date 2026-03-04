using System.Net;
using System.Net.Http.Json;
using WebApp.IntegrationTests.Common;

namespace WebApp.IntegrationTests.Products;

public class GetProductsTests
    : ProductApiTestBase, IClassFixture<CustomWebApplicationFactory>, IClassFixture<DatabaseFixture>
{
    public GetProductsTests(CustomWebApplicationFactory factory, DatabaseFixture databaseFixture)
        : base(factory, databaseFixture)
    {
    }

    [Fact]
    public async Task GetAll_EmptyDatabase_ReturnsOkWithEmptyArray()
    {
        // Arrange — empty DB (no seeding needed)

        // Act
        var resp = await Client.GetAsync("/products");

        // Assert
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var products = await resp.Content.ReadFromJsonAsync<Product[]>();
        Assert.NotNull(products);
        Assert.Empty(products);
    }

    [Fact]
    public async Task GetAll_AfterSeedingTwoProducts_ReturnsBothProducts()
    {
        // Arrange
        var a = await SeedProductAsync("Alpha", 1.00m);
        var b = await SeedProductAsync("Beta", 2.00m);

        // Act
        var resp = await Client.GetAsync("/products");

        // Assert
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var products = await resp.Content.ReadFromJsonAsync<Product[]>();
        Assert.NotNull(products);
        Assert.Contains(products, p => p.Id == a.Id && p.Title == "Alpha");
        Assert.Contains(products, p => p.Id == b.Id && p.Title == "Beta");
    }
}
