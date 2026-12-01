namespace BlackAuraCoffee.Api.DTOs
{
    public record CartDto(List<CartItemDto> Items, decimal TotalAmount);
    public record CartItemDto(int Id, int ProductId, string ProductName, string ImageUrl, string SizeName, List<ProductOptionDto> Options, decimal UnitPrice, int Quantity, decimal LineTotal);
}
