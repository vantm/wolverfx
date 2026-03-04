using System.Net;
using WebApp.IntegrationTests.Common;
using WebApp.Products.Models;

namespace WebApp.IntegrationTests.Products;

[Collection("Database")]
public class GetProductsTests(DatabaseFixture databaseFixture) : ApiTestBase(databaseFixture)
{
    [Fact]
    public async Task GetAll_AfterSeedingTwoProducts_ReturnsBothProducts()
    {
        // Arrange
        var a = await AlbaHost
            .PostRestJson<NewProduct>(new("Alpha", 1.00m), "/products")
            .Receive<Product>();

        var b = await AlbaHost
            .PostRestJson<NewProduct>(new("Beta", 2.00m), "/products")
            .Receive<Product>();

        await AlbaHost.Scenario(_ =>
        {
            // Act
            _.Get.Url("/products");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.OK);
            _.AssertThat(JsonContentAssertion.Create<Product[]>(products =>
            {
                Assert.NotNull(products);
                Assert.Contains(products, p => p.Id == a!.Id && p.Title == "Alpha");
                Assert.Contains(products, p => p.Id == b!.Id && p.Title == "Beta");
            }));
        });
    }
}
