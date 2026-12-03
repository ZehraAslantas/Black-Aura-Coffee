namespace BlackAuraCoffee.Api.DTOs;

public record CashierOrderDto(int Id, string ShortCode, string CustomerName, string Status, DateTime CreatedAt, List<OrderItemDto> Items);