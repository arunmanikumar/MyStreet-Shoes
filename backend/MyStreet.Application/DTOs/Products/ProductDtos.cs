using System.ComponentModel.DataAnnotations;
namespace MyStreet.Application.DTOs.Products;
public sealed class ProductResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public IReadOnlyList<string> Sizes { get; set; } = Array.Empty<string>();
    public int StockQty { get; set; }
}
public sealed class ProductUpsertRequest
{
    [Required, MaxLength(120)] public string Name { get; set; } = string.Empty;
    [Required, MaxLength(80)] public string Brand { get; set; } = string.Empty;
    [Required, MaxLength(2000)] public string Description { get; set; } = string.Empty;
    [Range(0.01, 100000)] public decimal Price { get; set; }
    [Required, MaxLength(500)] public string ImageUrl { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string SizesCsv { get; set; } = string.Empty;
    [Range(0, int.MaxValue)] public int StockQty { get; set; }
}
