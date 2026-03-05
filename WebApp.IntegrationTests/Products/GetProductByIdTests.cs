using System.Net;
using WebApp.IntegrationTests.Common;
using WebApp.Products.Models;

namespace WebApp.IntegrationTests.Products;

[Collection("Database")]
public class GetProductByIdTests(DatabaseFixture databaseFixture) : ApiTestBase(databaseFixture)
{
    [Fact]
    public async Task GetById_ExistingProduct_ReturnsOkWithProduct()
    {
        // Arrange
        var seeded = await AlbaHost
            .PostCreateAsync<ProductDto, NewProduct>(new("Widget", 4.99m), "/products");

        // Act
        var res = await AlbaHost.Scenario(_ =>
        {
            _.Get.Url($"/products/{seeded!.Id}");
            _.StatusCodeShouldBe(HttpStatusCode.OK);
        });

        var product = await res.ReadAsJsonAsync<ProductDto>();

        // Assert
        Assert.NotNull(product);
        Assert.Equal(seeded!.Id, product.Id);
        Assert.Equal("Widget", product.Title);
        Assert.Equal(4.99m, product.Price);
    }

    [Fact]
    public Task GetById_NonExistentId_ReturnsNotFound() =>
        AlbaHost.Scenario(_ =>
        {
            // Act
            _.Get.Url("/products/does-not-exist");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.NotFound);
        });
}
