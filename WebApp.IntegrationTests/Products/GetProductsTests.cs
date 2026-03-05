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
            .PostCreateAsync<ProductDto, NewProduct>(new("Alpha", 1.00m), "/products");

        var b = await AlbaHost
            .PostCreateAsync<ProductDto, NewProduct>(new("Beta", 2.00m), "/products");

        // Act
        var res = await AlbaHost.Scenario(_ =>
        {
            _.Get.Url("/products");
            _.StatusCodeShouldBe(HttpStatusCode.OK);
        });

        var products = await res.ReadAsJsonAsync<IReadOnlyList<ProductDto>>();

        // Assert
        Assert.NotNull(products);
        Assert.Contains(products, p => p.Id == a!.Id && p.Title == "Alpha");
        Assert.Contains(products, p => p.Id == b!.Id && p.Title == "Beta");
    }
}
