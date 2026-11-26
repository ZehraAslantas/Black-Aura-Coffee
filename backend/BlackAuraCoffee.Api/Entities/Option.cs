namespace BlackAuraCoffee.Api.Entities;

public class Option
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public ICollection<ProductOption> ProductOptions { get; set; } = new List<ProductOption>();
}
