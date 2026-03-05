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
    public Task GetAll_EmptyDatabase_ReturnsOkWithEmptyArray() =>
         AlbaHost.Scenario(_ =>
        {
            // Act
            _.Get.Url("/products");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.OK);
            _.AssertThat(JsonContentAssertion.Create<Product[]>(products =>
            {
                Assert.NotNull(products);
                Assert.Empty(products);
            }));
        });
}
