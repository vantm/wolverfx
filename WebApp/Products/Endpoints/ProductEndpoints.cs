using Marten;
using WebApp.Products.Models;
using Wolverine;
using Wolverine.Http;

namespace WebApp.Products.Endpoints;

public static class ProductEndpoints
{
    [WolverineGet("/products")]
    public static async Task<IReadOnlyList<ProductDto>> GetProducts(IQuerySession session)
    {
        var products = await session.Query<Product>()
            .ToListAsync();

        return products.Select(p => p.ToDto()).ToList().AsReadOnly();
    }

    [WolverineGet("/products/{id}", Name = nameof(GetProductById))]
    public static async Task<IResult> GetProductById(string id, IQuerySession session, CancellationToken cancellationToken)
    {
        var product = await session.LoadAsync<Product>(id, cancellationToken);
        return product is not null
            ? Results.Ok(product.ToDto())
            : Results.NotFound();
    }

    [WolverinePost("/products")]
    public static async Task<IResult> CreateProduct(NewProduct newProduct, IDocumentSession session, IMessageBus bus)
    {
        var product = Product.NewProduct(newProduct.Title, newProduct.Price);

        session.Store(product);

        await bus.PublishAsync(new ProductCreated(product.Id, product.Title));

        var dto = product.ToDto();
        var uri = $"/products/{dto.Id}";

        return Results.Created(uri, dto);
    }
}
