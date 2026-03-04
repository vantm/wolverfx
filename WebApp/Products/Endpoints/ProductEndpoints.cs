using Marten;
using WebApp.Products.Models;
using Wolverine;
using Wolverine.Http;

namespace WebApp.Products.Endpoints;

public static class ProductEndpoints
{
    [WolverineGet("/products")]
    public static Task<IReadOnlyList<Product>> GetProducts(IQuerySession session)
    {
        return session.Query<Product>().ToListAsync();
    }


    [WolverineGet("/products/{id}")]
    public static Task<Product?> GetProductById(string id, IQuerySession session, CancellationToken cancellationToken)
    {
        return session.LoadAsync<Product>(id, cancellationToken);
    }

    [WolverinePost("/products")]
    public static async Task<IResult> CreateProduct(NewProduct newProduct, IDocumentSession session, IMessageBus bus)
    {
        var product = Product.NewProduct(newProduct.Title, newProduct.Price);

        session.Store(product);

        await bus.PublishAsync(new ProductCreated(product.Id, product.Title));

        return Results.Created($"/products/{product.Id}", product);
    }
}