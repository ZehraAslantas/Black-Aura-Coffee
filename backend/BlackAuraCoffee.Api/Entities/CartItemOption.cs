namespace BlackAuraCoffee.Api.Entities;

public class CartItemOption
{
    public int CartItemId { get; set; }
    public int OptionId { get; set; }

    public CartItem CartItem { get; set; } = null!;
    public Option Option { get; set; } = null!;
}
