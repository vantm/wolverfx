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
            .RESTPostJson<NewProduct>(new("Old Title", 1.00m), "/products")
            .Receive<Product>();

        await AlbaHost.Scenario(_ =>
        {
            // Act
            _.Put.Json(new UpdateProduct("New Title", 99.99m)).ToUrl($"/products/{seeded!.Id}");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.NoContent);
        });
    }

    [Fact]
    public Task Update_NonExistentId_ReturnsNotFound() =>
        AlbaHost.Scenario(_ =>
        {
            // Act
            _.Put.Json(new UpdateProduct("Title", 10.00m)).ToUrl("/products/does-not-exist");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.NotFound);
        });

    [Fact]
    public async Task Update_EmptyTitle_ReturnsBadRequest()
    {
        // Arrange
        var seeded = await AlbaHost
            .RESTPostJson<NewProduct>(new("Test Product", 9.99m), "/products")
            .Receive<Product>();

        await AlbaHost.Scenario(_ =>
        {
            // Act
            _.Put.Json(new UpdateProduct("", 10.00m)).ToUrl($"/products/{seeded!.Id}");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.BadRequest);
        });
    }

    [Fact]
    public async Task Update_PriceZero_ReturnsBadRequest()
    {
        // Arrange
        var seeded = await AlbaHost
            .RESTPostJson<NewProduct>(new("Test Product", 9.99m), "/products")
            .Receive<Product>();

        await AlbaHost.Scenario(_ =>
        {
            // Act
            _.Put.Json(new UpdateProduct("Valid Title", 0m)).ToUrl($"/products/{seeded!.Id}");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.BadRequest);
        });
    }
}
