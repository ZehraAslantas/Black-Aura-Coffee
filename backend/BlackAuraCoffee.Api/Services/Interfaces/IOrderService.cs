using BlackAuraCoffee.Api.DTOs;

namespace BlackAuraCoffee.Api.Services.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(int userId, string iyzicoPaymentId, decimal paidAmount);
    Task<List<OrderDto>> GetMyOrdersAsync(int userId);
    Task<OrderDto> GetMyOrderByIdAsync(int userId, int orderId);
    Task<OrderDto?> GetByIyzicoPaymentIdAsync(string iyzicoPaymentId);
    Task CancelOrderAsync(int orderId, int userId, bool isStaff, string ip);
}