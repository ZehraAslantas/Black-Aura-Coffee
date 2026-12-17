namespace BlackAuraCoffee.Api.Entities;
using System.ComponentModel.DataAnnotations;

public class Product
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;
    public int? StockQuantity { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public ICollection<ProductSize> Sizes { get; set; } = new List<ProductSize>();
    public ICollection<ProductOption> ProductOptions { get; set; } = new List<ProductOption>();
}
