using System.Net;

namespace WebApp.IntegrationTests;

public class DeleteProductTests :
    ApiTestBase, IClassFixture<CustomWebApplicationFactory>, IClassFixture<DatabaseFixture>
{
    public DeleteProductTests(CustomWebApplicationFactory factory, DatabaseFixture databaseFixture) : base(factory, databaseFixture)
    {
    }

    // DELETE /products/{id} — existing product → 204
    [Fact]
    public async Task Delete_ExistingProduct_ReturnsNoContent()
    {
        var seeded = await SeedProductAsync("To Delete", 3.00m);

        var resp = await Client.DeleteAsync($"/products/{seeded.Id}");

        Assert.Equal(HttpStatusCode.NoContent, resp.StatusCode);
    }

    // DELETE /products/{id} — already-deleted product → 404
    [Fact]
    public async Task Delete_AlreadyDeletedProduct_ReturnsNotFound()
    {
        var seeded = await SeedProductAsync("Delete Twice", 3.00m);
        
        await Client.DeleteAsync($"/products/{seeded.Id}");

        var resp = await Client.DeleteAsync($"/products/{seeded.Id}");

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    // DELETE /products/{id} — non-existent ID → 404
    [Fact]
    public async Task Delete_NonExistentId_ReturnsNotFound()
    {
        var resp = await Client.DeleteAsync("/products/does-not-exist");

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }
}
