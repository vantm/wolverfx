using System.ComponentModel.DataAnnotations;

namespace WebApp;

public record Product(
    string Id,
    [StringLength(200, MinimumLength = 1)] string Title,
    [Range(0.01, double.MaxValue)] decimal Price);

public record NewProduct(
    [Required, StringLength(200, MinimumLength = 1)] string Title,
    [Range(0.01, double.MaxValue)] decimal Price);