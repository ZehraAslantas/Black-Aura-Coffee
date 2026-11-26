namespace BlackAuraCoffee.Api.Entities;

public class ProductSize
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Label { get; set; } 
    public decimal Price { get; set; }

    public Product Product { get; set; } = null!;
}
