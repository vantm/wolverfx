using System.Net;
using Alba;
using WebApp.IntegrationTests.Common;
using WebApp.Products.Models;

namespace WebApp.IntegrationTests.Products;

[Collection("Database")]
public class CreateProductTests(DatabaseFixture databaseFixture) : ApiTestBase(databaseFixture)
{
    [Fact]
    public Task Create_ValidProduct_ReturnsCreatedWithLocationHeader() =>
        AlbaHost.Scenario(_ =>
        {
            // Arrange
            var body = new NewProduct("Gadget", 19.99m);

            // Act
            _.Post.Json(body).ToUrl("/products");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.Created);
            _.Header(nameof(HttpResponseHeader.Location)).SingleValueShouldMatch("^/products/");
        });

    [Fact]
    public Task Create_ValidProduct_ResponseBodyReflectsSentData() =>
        AlbaHost.Scenario(_ =>
        {
            // Arrange
            var body = new NewProduct("Gadget", 19.99m);

            // Act
            _.Post.Json(body).ToUrl("/products");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.Created);
            _.AssertThat(JsonContentAssertion.Create<Product>(product =>
            {
                Assert.NotNull(product);
                Assert.False(string.IsNullOrWhiteSpace(product.Id));
                Assert.Equal("Gadget", product.Title);
                Assert.Equal(19.99m, product.Price);
            }));
        });

    [Fact]
    public async Task Create_ValidProduct_IsRetrievableViaGet()
    {
        // Arrange
        var created = await AlbaHost
            .RESTPostJson<NewProduct>(new("Retrievable", 5.00m), "/products")
            .Receive<Product>();

        await AlbaHost.Scenario(_ =>
        {
            // Act
            _.Get.Url($"/products/{created!.Id}");

            // Assert
            _.StatusCodeShouldBeOk();
            _.AssertThat(JsonContentAssertion.Create<Product>(product =>
            {
                Assert.NotNull(product);
                Assert.Equal(created.Id, product.Id);
                Assert.Equal("Retrievable", product.Title);
            }));
        });
    }

    [Fact]
    public Task Create_EmptyTitle_ReturnsBadRequest() =>
        AlbaHost.Scenario(_ =>
        {
            // Arrange
            var body = new NewProduct("", 9.99m);

            // Act
            _.Post.Json(body).ToUrl("/products");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.BadRequest);
        });

    [Fact]
    public Task Create_TitleExceeding200Chars_ReturnsBadRequest() =>
        AlbaHost.Scenario(_ =>
        {
            // Arrange
            var body = new NewProduct(new string('A', 201), 9.99m);

            // Act
            _.Post.Json(body).ToUrl("/products");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.BadRequest);
        });

    [Fact]
    public Task Create_PriceZero_ReturnsBadRequest() =>
        AlbaHost.Scenario(_ =>
        {
            // Arrange
            var body = new NewProduct("Zero Price", 0m);

            // Act
            _.Post.Json(body).ToUrl("/products");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.BadRequest);
        });

    [Fact]
    public Task Create_NegativePrice_ReturnsBadRequest() =>
        AlbaHost.Scenario(_ =>
        {
            // Arrange
            var body = new NewProduct("Negative Price", -1.00m);

            // Act
            _.Post.Json(body).ToUrl("/products");

            // Assert
            _.StatusCodeShouldBe(HttpStatusCode.BadRequest);
        });
}
