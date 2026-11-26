namespace BlackAuraCoffee.Api.Entities;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int? ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SizeName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }

    public ICollection<OrderItemOption> OrderItemOptions { get; set; } = new List<OrderItemOption>();
    public Order Order { get; set; } = null!;
    public Product? Product { get; set; } 
}
