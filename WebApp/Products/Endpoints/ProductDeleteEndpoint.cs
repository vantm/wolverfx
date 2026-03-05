using Marten;
using WebApp.Products.Models;
using Wolverine;
using Wolverine.Http;

namespace WebApp.Products.Endpoints;

public static class ProductDeleteEndpoint
{
    public static async Task<(Product? product, IResult result)> LoadAsync(
        string id,
        IDocumentSession session,
        CancellationToken cancellationToken)
    {
        var product = await session.LoadAsync<Product>(id, cancellationToken);
        return product is not null
            ? (product, WolverineContinue.Result())
            : (product, Results.NotFound());
    }

    [WolverineDelete("/products/{id}")]
    public static async Task<IResult> DeleteProduct(
        string id,
        [NotBody] Product product,
        IDocumentSession session,
        IMessageBus bus)
    {
        session.Delete<Product>(id);

        await bus.PublishAsync(new ProductDeleted(product.Id, product.Title));

        return Results.Ok();
    }
}
