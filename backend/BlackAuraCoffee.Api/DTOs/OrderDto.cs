namespace BlackAuraCoffee.Api.DTOs;

public record OrderDto(int Id, string OrderNumber, string Status, decimal TotalAmount, DateTime CreatedAt, List<OrderItemDto> Items);

public record OrderItemDto(int Id, string ProductName, string SizeName, decimal UnitPrice, int Quantity, decimal LineTotal, List<OrderItemOptionDto> Options);

public record OrderItemOptionDto(string Name, decimal Price);