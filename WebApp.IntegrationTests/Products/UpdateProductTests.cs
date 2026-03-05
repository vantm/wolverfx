using System.Net;
using WebApp.IntegrationTests.Common;
using WebApp.Products.Models;

namespace WebApp.IntegrationTests.Products;

[Collection("Database")]
public class UpdateProductTests(DatabaseFixture databaseFixture) : ApiTestBase(databaseFixture)
{
    [Fact]
    public async Task Update_ExistingProduct_ReturnsNoContent()
    {
        // Arrange
        var seeded = await AlbaHost
            .PostCreateAsync<ProductDto, NewProduct>(new("Old Title", 1.00m), "/products");

        // Act & Assert
        await AlbaHost.Scenario(_ =>
        {
            _.Put.Json(new UpdateProduct("New Title", 99.99m)).ToUrl($"/products/{seeded!.Id}");
            _.StatusCodeShouldBe(HttpStatusCode.NoContent);
        });
    }

    [Fact]
    public Task Update_NonExistentId_ReturnsNotFound()
    {
        // Arrange
        var body = new UpdateProduct("Title", 10.00m);

        // Act && Assert
        return AlbaHost.Scenario(_ =>
        {
            _.Put.Json(body).ToUrl("/products/does-not-exist");
            _.StatusCodeShouldBe(HttpStatusCode.NotFound);
        });
    }

    [Fact]
    public async Task Update_EmptyTitle_ReturnsBadRequest()
    {
        // Arrange
        var seeded = await AlbaHost
            .PostCreateAsync<ProductDto, NewProduct>(new("Test Product", 9.99m), "/products");

        var body = new UpdateProduct("", 10.00m);

        // Act & Assert
        await AlbaHost.Scenario(_ =>
        {
            _.Put.Json(body).ToUrl($"/products/{seeded!.Id}");
            _.StatusCodeShouldBe(HttpStatusCode.BadRequest);
        });
    }

    [Fact]
    public async Task Update_PriceZero_ReturnsBadRequest()
    {
        // Arrange
        var seeded = await AlbaHost
            .PostCreateAsync<ProductDto, NewProduct>(new("Test Product", 9.99m), "/products");

        var body = new UpdateProduct("Valid Title", 0m);

        // Act & Assert
        await AlbaHost.Scenario(_ =>
        {
            _.Put.Json(body).ToUrl($"/products/{seeded!.Id}");
            _.StatusCodeShouldBe(HttpStatusCode.BadRequest);
        });
    }
}
