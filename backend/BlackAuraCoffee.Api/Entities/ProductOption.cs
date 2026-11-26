namespace BlackAuraCoffee.Api.Entities;

public class ProductOption
{
    public int ProductId { get; set; }
    public int OptionId { get; set; }

    public Product Product { get; set; } = null!;
    public Option Option { get; set; } = null!;
}
