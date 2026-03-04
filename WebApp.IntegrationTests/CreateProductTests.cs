using System.Net;
using System.Net.Http.Json;

namespace WebApp.IntegrationTests;

public class CreateProductTests 
    : ApiTestBase, IClassFixture<CustomWebApplicationFactory>, IClassFixture<DatabaseFixture>
{
    public CreateProductTests(CustomWebApplicationFactory factory, DatabaseFixture databaseFixture) 
        : base(factory, databaseFixture)
    {
    }

    // POST /products — valid product returns 201 with Location header
    [Fact]
    public async Task Create_ValidProduct_ReturnsCreatedWithLocationHeader()
    {
        var body = new NewProduct("Gadget", 19.99m);

        var resp = await Client.PostAsJsonAsync("/products", body);

        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
        Assert.NotNull(resp.Headers.Location);
        Assert.StartsWith("/products/", resp.Headers.Location.ToString());
    }

    // POST /products — response body has correct data
    [Fact]
    public async Task Create_ValidProduct_ResponseBodyReflectsSentData()
    {
        var body = new NewProduct("Gadget", 19.99m);

        var resp = await Client.PostAsJsonAsync("/products", body);
        var product = await resp.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(product);
        Assert.False(string.IsNullOrWhiteSpace(product.Id));
        Assert.Equal("Gadget", product.Title);
        Assert.Equal(19.99m, product.Price);
    }

    // POST /products — created product is retrievable via GET
    [Fact]
    public async Task Create_ValidProduct_IsRetrievableViaGet()
    {
        var body = new NewProduct("Retrievable", 5.00m);
        var createResp = await Client.PostAsJsonAsync("/products", body);
        var created = await createResp.Content.ReadFromJsonAsync<Product>();

        var getResp = await Client.GetAsync($"/products/{created!.Id}");

        Assert.Equal(HttpStatusCode.OK, getResp.StatusCode);
        var fetched = await getResp.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(fetched);
        Assert.Equal(created.Id, fetched.Id);
        Assert.Equal("Retrievable", fetched.Title);
    }

    // POST /products — empty title → 400
    [Fact]
    public async Task Create_EmptyTitle_ReturnsBadRequest()
    {
        var body = new NewProduct("", 9.99m);

        var resp = await Client.PostAsJsonAsync("/products", body);

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    // POST /products — title exceeding 200 chars → 400
    [Fact]
    public async Task Create_TitleExceeding200Chars_ReturnsBadRequest()
    {
        var body = new NewProduct(new string('A', 201), 9.99m);

        var resp = await Client.PostAsJsonAsync("/products", body);

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    // POST /products — price = 0 → 400
    [Fact]
    public async Task Create_PriceZero_ReturnsBadRequest()
    {
        var body = new NewProduct("Zero Price", 0m);

        var resp = await Client.PostAsJsonAsync("/products", body);

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    // POST /products — negative price → 400
    [Fact]
    public async Task Create_NegativePrice_ReturnsBadRequest()
    {
        var body = new NewProduct("Negative Price", -1.00m);

        var resp = await Client.PostAsJsonAsync("/products", body);

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }
}