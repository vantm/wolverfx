using System.Net;
using WebApp.IntegrationTests.Common;
using WebApp.Products.Models;

namespace WebApp.IntegrationTests.Products;

[Collection("Database")]
public class DeleteProductTests(DatabaseFixture databaseFixture) : ApiTestBase(databaseFixture)
{
    [Fact]
    public async Task Delete_ExistingProduct_ReturnsNoContent()
    {
        // Arrange
        var seeded = await AlbaHost
            .PostRestJson<NewProduct>(new("To Delete", 3.00m), "/products")
            .Receive<Product>();

        await AlbaHost.Scenario(_ =>
        {
            // Act
            _.Delete.Url($"/products/{seeded!.Id}");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.OK);
        });
    }

    [Fact]
    public async Task Delete_AlreadyDeletedProduct_ReturnsNotFound()
    {
        // Arrange
        var seeded = await AlbaHost
            .PostRestJson<NewProduct>(new("Delete Twice", 3.00m), "/products")
            .Receive<Product>();

        await AlbaHost.Scenario(_ =>
        {
            // Arrange: first delete
            _.Delete.Url($"/products/{seeded!.Id}");
            _.StatusCodeShouldBe(HttpStatusCode.OK);
        });

        await AlbaHost.Scenario(_ =>
        {
            // Act
            _.Delete.Url($"/products/{seeded!.Id}");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.NotFound);
        });
    }

    [Fact]
    public Task Delete_NonExistentId_ReturnsNotFound() =>
        AlbaHost.Scenario(_ =>
        {
            // Act
            _.Delete.Url("/products/does-not-exist");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.NotFound);
        });
}
