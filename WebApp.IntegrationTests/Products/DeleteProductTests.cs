using System.Net;
using WebApp.IntegrationTests.Common;

namespace WebApp.IntegrationTests.Products;

public class DeleteProductTests
    : ProductApiTestBase, IClassFixture<CustomWebApplicationFactory>, IClassFixture<DatabaseFixture>
{
    public DeleteProductTests(CustomWebApplicationFactory factory, DatabaseFixture databaseFixture)
        : base(factory, databaseFixture)
    {
    }

    [Fact]
    public async Task Delete_ExistingProduct_ReturnsNoContent()
    {
        // Arrange
        var seeded = await SeedProductAsync("To Delete", 3.00m);

        // Act
        var resp = await Client.DeleteAsync($"/products/{seeded.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, resp.StatusCode);
    }

    [Fact]
    public async Task Delete_AlreadyDeletedProduct_ReturnsNotFound()
    {
        // Arrange
        var seeded = await SeedProductAsync("Delete Twice", 3.00m);
        await Client.DeleteAsync($"/products/{seeded.Id}");

        // Act
        var resp = await Client.DeleteAsync($"/products/{seeded.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    [Fact]
    public async Task Delete_NonExistentId_ReturnsNotFound()
    {
        // Arrange — no seeding; using a known-absent ID

        // Act
        var resp = await Client.DeleteAsync("/products/does-not-exist");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }
}
