using System.Net;
using Alba;
using WebApp.IntegrationTests.Common;
using WebApp.Products.Models;

namespace WebApp.IntegrationTests.Products;

[Collection("Database")]
public class CreateProductTests(DatabaseFixture databaseFixture) : ApiTestBase(databaseFixture)
{
    [Fact]
    public async Task Create_ValidProduct_ReturnsCreatedWithLocationHeader()
    {
        // Arrange
        var body = new NewProduct("Gadget", 19.99m);

        // Act
        var res = await AlbaHost.Scenario(_ =>
        {
            _.Post.Json(body).ToUrl("/products");

            _.StatusCodeShouldBe(HttpStatusCode.Created);
            _.Header(nameof(HttpResponseHeader.Location)).SingleValueShouldMatch("^/products/");
        });

        // Assert
        var product = await res.ReadAsJsonAsync<ProductDto>();

        Assert.NotNull(product);
        Assert.NotEmpty(product.Id);
        Assert.Equal(body.Title, product.Title);
        Assert.Equal(body.Price, product.Price);
    }

    [Fact]
    public async Task Create_ValidProduct_ResponseBodyReflectsSentData()
    {
        // Arrange
        var body = new NewProduct("Gadget", 19.99m);

        // Act
        var res = await AlbaHost.Scenario(_ =>
        {
            _.Post.Json(body).ToUrl("/products");
            _.StatusCodeShouldBe(HttpStatusCode.Created);
        });

        // Assert
        var product = await res.ReadAsJsonAsync<ProductDto>();

        Assert.NotNull(product);
        Assert.False(string.IsNullOrWhiteSpace(product.Id));
        Assert.Equal("Gadget", product.Title);
        Assert.Equal(19.99m, product.Price);

    }
    [Fact]
    public async Task Create_ValidProduct_IsRetrievableViaGet()
    {
        // Arrange
        var created = await AlbaHost
            .PostCreateAsync<ProductDto, NewProduct>(new("Retrievable", 5.00m), "/products");

        // Act
        var res = await AlbaHost.Scenario(_ =>
        {
            _.Get.Url($"/products/{created!.Id}");
            _.StatusCodeShouldBeOk();
        });

        // Assert
        var product = await res.ReadAsJsonAsync<ProductDto>();

        Assert.NotNull(product);
        Assert.Equal(created!.Id, product.Id);
        Assert.Equal("Retrievable", product.Title);
    }

    [Fact]
    public Task Create_EmptyTitle_ReturnsBadRequest()
    {
        // Arrange
        var body = new NewProduct("", 9.99m);

        // Act & Assert
        return AlbaHost.Scenario(_ =>
        {
            _.Post.Json(body).ToUrl("/products");
            _.StatusCodeShouldBe(HttpStatusCode.BadRequest);
        });
    }

    [Fact]
    public Task Create_TitleExceeding200Chars_ReturnsBadRequest()
    {
        // Arrange
        var body = new NewProduct(new string('A', 201), 9.99m);

        // Act & Assert
        return AlbaHost.Scenario(_ =>
        {
            _.Post.Json(body).ToUrl("/products");
            _.StatusCodeShouldBe(HttpStatusCode.BadRequest);
        });
    }

    [Fact]
    public Task Create_PriceZero_ReturnsBadRequest()
    {
        // Arrange
        var body = new NewProduct("Zero Price", 0m);

        // Act & Assert
        return AlbaHost.Scenario(_ =>
        {
            _.Post.Json(body).ToUrl("/products");
            _.StatusCodeShouldBe(HttpStatusCode.BadRequest);
        });
    }

    [Fact]
    public Task Create_NegativePrice_ReturnsBadRequest()
    {
        // Arrange
        var body = new NewProduct("Negative Price", -1.00m);

        // Act & Assert
        return AlbaHost.Scenario(_ =>
        {
            _.Post.Json(body).ToUrl("/products");
            _.StatusCodeShouldBe(HttpStatusCode.BadRequest);
        });
    }
}
