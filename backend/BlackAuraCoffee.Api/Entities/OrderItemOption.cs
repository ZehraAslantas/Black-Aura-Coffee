namespace BlackAuraCoffee.Api.Entities;

public class OrderItemOption
{
    public int Id { get; set; }
    public int OrderItemId { get; set; }
    public string OptionName { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public OrderItem OrderItem { get; set; } = null!;
}
