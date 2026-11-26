namespace BlackAuraCoffee.Api.Entities;

public class CartItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductSizeId { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<CartItemOption> CartItemOptions { get; set; } = new List<CartItemOption>();
    public ProductSize ProductSize { get; set; } = null!;
    public User User { get; set; } = null!;
}
