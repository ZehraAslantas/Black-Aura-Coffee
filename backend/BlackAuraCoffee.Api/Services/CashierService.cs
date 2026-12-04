using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Entities.Enums;
using BlackAuraCoffee.Api.Exceptions;
using BlackAuraCoffee.Api.Hubs;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace BlackAuraCoffee.Api.Services;

public class CashierService : ICashierService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IHubContext<OrderHub> _hubContext;

    public CashierService(IOrderRepository orderRepository, IHubContext<OrderHub> hubContext)
    {
        _orderRepository = orderRepository;
        _hubContext = hubContext;
    }

    public async Task AdvanceStatusAsync(int orderId, int baristaId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId)
            ?? throw new NotFoundException("Sipariş bulunamadı");

        switch (order.Status)
        {
            case OrderStatus.Paid:
                order.Status = OrderStatus.Preparing;
                order.PreparedByUserId = baristaId;
                break;

            case OrderStatus.Preparing:
                order.Status = OrderStatus.Ready;
                break;

            case OrderStatus.Ready:
                order.Status = OrderStatus.Delivered;
                order.DeliveredAt = DateTime.UtcNow;
                break;

            default:
                throw new BadRequestException("Bu sipariş ilerletilemez.");
        }
        await _orderRepository.SaveChangesAsync();
        if (order.Status == OrderStatus.Ready)
        {
            await _hubContext.Clients.User(order.UserId.ToString())
                .SendAsync("OrderReady", new { order.Id, order.OrderNumber });
        }
    }

    public async Task<List<CashierOrderDto>> GetActiveOrdersAsync()
    {
        var orders = await _orderRepository.GetActiveOrdersAsync();
        return orders.Select(ToCashierDto).ToList();
    }
    private static CashierOrderDto ToCashierDto(Order order)
    {
        var items = order.OrderItems
            .Select(oi => new OrderItemDto(
                oi.Id, oi.ProductName, oi.SizeName, oi.UnitPrice, oi.Quantity, oi.LineTotal,
                oi.OrderItemOptions.Select(o => new OrderItemOptionDto(o.OptionName, o.Price)).ToList()))
            .ToList();

        return new CashierOrderDto(
            order.Id,
            order.OrderNumber[^6..],
            order.User.FirstName,
            order.Status.ToString(),
            order.CreatedAt,
            items);
    }
}
