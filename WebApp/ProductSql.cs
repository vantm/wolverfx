namespace WebApp;

internal static class ProductSql
{
    public const string GetAll = "SELECT id, title, price FROM product";
    public const string GetById = "SELECT id, title, price FROM product WHERE id = @id";
    public const string Insert = "INSERT INTO product (id, title, price) VALUES (@Id, @Title, @Price)";
    public const string Update = "UPDATE product SET title = @Title, price = @Price WHERE id = @Id";
    public const string Delete = "DELETE FROM product WHERE id = @id";
}