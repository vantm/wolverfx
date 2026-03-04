using System.Net;
using System.Net.Http.Json;
using WebApp.IntegrationTests.Common;
using WebApp.Products;
using WebApp.Products.Models;

namespace WebApp.IntegrationTests.Products;

/// <summary>
/// Tests that run against an empty database are isolated in this class because xUnit runs test classes in parallel.
/// No test in this class may seed data.
/// </summary>
public class GetProductsOnEmptyDatabaseTests
    : ProductApiTestBase, IClassFixture<CustomWebApplicationFactory>, IClassFixture<DatabaseFixture>
{
    public GetProductsOnEmptyDatabaseTests(CustomWebApplicationFactory factory, DatabaseFixture databaseFixture)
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
}