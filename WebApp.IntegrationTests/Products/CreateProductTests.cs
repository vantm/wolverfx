using System.Net;
using System.Net.Http.Json;
using WebApp.IntegrationTests.Common;

namespace WebApp.IntegrationTests.Products;

public class CreateProductTests
    : ProductApiTestBase, IClassFixture<CustomWebApplicationFactory>, IClassFixture<DatabaseFixture>
{
    public CreateProductTests(CustomWebApplicationFactory factory, DatabaseFixture databaseFixture)
        : base(factory, databaseFixture)
    {
    }

    [Fact]
    public async Task Create_ValidProduct_ReturnsCreatedWithLocationHeader()
    {
        // Arrange
        var body = new NewProduct("Gadget", 19.99m);

        // Act
        var resp = await Client.PostAsJsonAsync("/products", body);

        // Assert
        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
        Assert.NotNull(resp.Headers.Location);
        Assert.StartsWith("/products/", resp.Headers.Location.ToString());
    }

    [Fact]
    public async Task Create_ValidProduct_ResponseBodyReflectsSentData()
    {
        // Arrange
        var body = new NewProduct("Gadget", 19.99m);

        // Act
        var resp = await Client.PostAsJsonAsync("/products", body);

        // Assert
        var product = await resp.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(product);
        Assert.False(string.IsNullOrWhiteSpace(product.Id));
        Assert.Equal("Gadget", product.Title);
        Assert.Equal(19.99m, product.Price);
    }

    [Fact]
    public async Task Create_ValidProduct_IsRetrievableViaGet()
    {
        // Arrange
        var body = new NewProduct("Retrievable", 5.00m);
        var createResp = await Client.PostAsJsonAsync("/products", body);
        var created = await createResp.Content.ReadFromJsonAsync<Product>();

        // Act
        var getResp = await Client.GetAsync($"/products/{created!.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResp.StatusCode);
        var fetched = await getResp.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(fetched);
        Assert.Equal(created.Id, fetched.Id);
        Assert.Equal("Retrievable", fetched.Title);
    }

    [Fact]
    public async Task Create_EmptyTitle_ReturnsBadRequest()
    {
        // Arrange
        var body = new NewProduct("", 9.99m);

        // Act
        var resp = await Client.PostAsJsonAsync("/products", body);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Create_TitleExceeding200Chars_ReturnsBadRequest()
    {
        // Arrange
        var body = new NewProduct(new string('A', 201), 9.99m);

        // Act
        var resp = await Client.PostAsJsonAsync("/products", body);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Create_PriceZero_ReturnsBadRequest()
    {
        // Arrange
        var body = new NewProduct("Zero Price", 0m);

        // Act
        var resp = await Client.PostAsJsonAsync("/products", body);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Create_NegativePrice_ReturnsBadRequest()
    {
        // Arrange
        var body = new NewProduct("Negative Price", -1.00m);

        // Act
        var resp = await Client.PostAsJsonAsync("/products", body);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }
}
