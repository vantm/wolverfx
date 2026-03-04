using Carter;
using Npgsql;
using Dapper;

namespace WebApp.Products;

public class ProductModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/products", async (NpgsqlDataSource db) =>
        {
            await using var conn = await db.OpenConnectionAsync();
            var products = await conn.QueryAsync<Product>(ProductSql.GetAll);
            return Results.Ok(products);
        });

        app.MapGet("/products/{id}", async (string id, NpgsqlDataSource db) =>
        {
            await using var conn = await db.OpenConnectionAsync();
            var product = await conn.QuerySingleOrDefaultAsync<Product>(
                ProductSql.GetById, new { id });
            return product is null ? Results.NotFound() : Results.Ok(product);
        });

        app.MapPost("/products", async (NewProduct newProduct, NpgsqlDataSource db) =>
        {
            var product = new Product(Guid.CreateVersion7().ToString(), newProduct.Title, newProduct.Price);
            await using var conn = await db.OpenConnectionAsync();
            await conn.ExecuteAsync(ProductSql.Insert, product);
            return Results.Created($"/products/{product.Id}", product);
        });

        app.MapPut("/products/{id}", async (string id, Product product, NpgsqlDataSource db) =>
        {
            await using var conn = await db.OpenConnectionAsync();
            var affected = await conn.ExecuteAsync(
                ProductSql.Update, new { product.Title, product.Price, Id = id });
            return affected == 0 ? Results.NotFound() : Results.Ok(product with { Id = id });
        });

        app.MapDelete("/products/{id}", async (string id, NpgsqlDataSource db) =>
        {
            await using var conn = await db.OpenConnectionAsync();
            var affected = await conn.ExecuteAsync(ProductSql.Delete, new { id });
            return affected == 0 ? Results.NotFound() : Results.NoContent();
        });
    }
}