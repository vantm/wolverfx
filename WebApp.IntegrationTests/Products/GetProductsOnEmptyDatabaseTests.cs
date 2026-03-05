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
        var res = await AlbaHost.Scenario(_ =>
        {
            // Act
            _.Get.Url("/products");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.OK);
        });

        var products = await res.ReadAsJsonAsync<IReadOnlyList<ProductDto>>();

        Assert.NotNull(products);
        Assert.Empty(products);
    }
}
