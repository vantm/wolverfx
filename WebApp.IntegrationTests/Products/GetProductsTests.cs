using System.Net;
using System.Net.Http.Json;
using WebApp.IntegrationTests.Common;
using WebApp.Products;
using WebApp.Products.Models;

namespace WebApp.IntegrationTests.Products;

[Collection("Database")]
public class GetProductsTests : ProductApiTestBase, IClassFixture<CustomWebApplicationFactory>
{
    public GetProductsTests(CustomWebApplicationFactory factory, DatabaseFixture databaseFixture)
        : base(factory, databaseFixture)
    {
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