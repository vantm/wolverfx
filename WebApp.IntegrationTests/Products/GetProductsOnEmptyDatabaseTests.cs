using System.Net;
using System.Net.Http.Json;
using WebApp.IntegrationTests.Common;

namespace WebApp.IntegrationTests.Products;

/// <summary>
/// Test cases are run parallelly, so testing on empty database can not run along with ones are needing to seed data.
/// Separating them into a new class and test cases in this class should never seed any data.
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