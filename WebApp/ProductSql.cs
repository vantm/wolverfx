namespace WebApp;

public static class ProductSql
{
	public const string CreateTable = """
	                                  CREATE TABLE public.product (
	                                  	id varchar(50) NOT NULL,
	                                  	title varchar(200) NOT NULL,
	                                  	price numeric NOT NULL,
	                                  	CONSTRAINT product_pk PRIMARY KEY (id)
	                                  );
	                                  """;
    public const string GetAll = "SELECT id, title, price FROM product";
    public const string GetById = "SELECT id, title, price FROM product WHERE id = @id";
    public const string Insert = "INSERT INTO product (id, title, price) VALUES (@Id, @Title, @Price)";
    public const string Update = "UPDATE product SET title = @Title, price = @Price WHERE id = @Id";
    public const string Delete = "DELETE FROM product WHERE id = @id";
}