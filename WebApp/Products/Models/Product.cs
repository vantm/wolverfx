namespace WebApp.Products.Models;

public class Product
{
    public static Product NewProduct(string title, decimal price)
    {
        return new Product
        {
            Id = Guid.CreateVersion7().ToString("N"),
            Title = title,
            Price = price
        };
    }

    public static Product Create(string id, string title, decimal price)
    {
        return new Product
        {
            Id = id,
            Title = title,
            Price = price
        };
    }

    public string Id { get; set; } = null!;
    public string Title { get; set; } = null!;
    public decimal Price { get; set; }

    public ProductDto ToDto()
    {
        return new(Id, Title, Price);
    }
}
