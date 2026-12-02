using BlackAuraCoffee.Api.DTOs;

namespace BlackAuraCoffee.Api.Services.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(int userId);
    Task<List<OrderDto>> GetMyOrdersAsync(int userId);
    Task<OrderDto> GetMyOrderByIdAsync(int userId, int orderId);
}