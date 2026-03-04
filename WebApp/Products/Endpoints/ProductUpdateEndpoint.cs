using Marten;
using WebApp.Products.Models;
using Wolverine.Http;

namespace WebApp.Products.Endpoints;

public static class ProductUpdateEndpoint
{
    public static async Task<(Product? product, IResult result)> LoadAsync(
        string id, UpdateProduct command, IDocumentSession session)
    {
        var product = await session.LoadAsync<Product>(id);
        return product is not null
            ? (product, WolverineContinue.Result())
            : (product, Results.NotFound());
    }

    [WolverinePut("/products/{id}")]
    public static void Handle(string id, UpdateProduct command, Product product, IDocumentSession session)
    {
        product.Title = command.Title;
        product.Price = command.Price;
        session.Store(product);
    }
}