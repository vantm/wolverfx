using System.Net;
using WebApp.IntegrationTests.Common;
using WebApp.Products.Models;

namespace WebApp.IntegrationTests.Products;

/// <summary>
/// Tests that run against an empty database are isolated in this class because xUnit runs test classes in parallel.
/// No test in this class may seed data.
/// </summary>
public class GetProductsOnEmptyDatabaseTests(DatabaseFixture databaseFixture)
    : ApiTestBase(databaseFixture), IClassFixture<DatabaseFixture>
{
    [Fact]
    public async Task GetAll_EmptyDatabase_ReturnsOkWithEmptyArray()
    {
        // Act
        var res = await AlbaHost.Scenario(_ =>
        {
            _.Get.Url("/products");
            _.StatusCodeShouldBe(HttpStatusCode.OK);
        });

        // Assert
        var products = await res.ReadAsJsonAsync<ProductDto[]>();

        Assert.NotNull(products);
        Assert.Empty(products);
    }
}
