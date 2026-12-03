using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Exceptions;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services.Interfaces;

namespace BlackAuraCoffee.Api.Services;

public class OrderService : IOrderService
{
    private readonly ICartRepository _cartRepository;
    private readonly IOrderRepository _orderRepository;

    public OrderService(ICartRepository cartRepository, IOrderRepository orderRepository)
    {
        _cartRepository = cartRepository;
        _orderRepository = orderRepository;
    }

    public async Task<OrderDto> CreateOrderAsync(int userId, string iyzicoPaymentId, decimal paidAmount)
    {
        var cartItems = await _cartRepository.GetByUserIdAsync(userId);

        if (cartItems.Count == 0)
            throw new BadRequestException("Sepetiniz boş.");

        var productGroups = cartItems
            .GroupBy(ci => ci.ProductSize.ProductId)
            .Select(g => new { Product = g.First().ProductSize.Product, Quantity = g.Sum(ci => ci.Quantity) })
            .ToList();

        foreach (var group in productGroups)
        {
            if (!group.Product.IsAvailable)
                throw new BadRequestException($"{group.Product.Name} şu anda satışta değil.");

            if (group.Product.StockQuantity.HasValue && group.Product.StockQuantity.Value < group.Quantity)
                throw new BadRequestException($"{group.Product.Name} için yeterli stok yok.");
        }

        var orderItems = cartItems.Select(ToOrderItem).ToList();

        var order = new Order
        {
            OrderNumber = GenerateOrderNumber(),
            UserId = userId,
            TotalAmount = orderItems.Sum(oi => oi.LineTotal),
            OrderItems = orderItems
        };

        if (order.TotalAmount != paidAmount)
            throw new BadRequestException("Sepet tutarı ödenen tutarla uyuşmuyor.");

        order.Payment = new Payment
        {
            IyzicoPaymentId = iyzicoPaymentId,
            Amount = paidAmount
        };

        foreach (var group in productGroups)
        {
            if (group.Product.StockQuantity.HasValue)
                group.Product.StockQuantity -= group.Quantity;
        }

        await _orderRepository.CreateAsync(order, cartItems);

        return ToDto(order);
    }
    public async Task<OrderDto> GetMyOrderByIdAsync(int userId, int orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);

        if (order == null || order.UserId != userId)
            throw new NotFoundException("Sipariş bulunamadı.");

        return ToDto(order);
    }
    public async Task<List<OrderDto>> GetMyOrdersAsync(int userId)
    {
        var orders = await _orderRepository.GetByUserIdAsync(userId);
        return orders.Select(ToDto).ToList();
    }

    private static OrderItem ToOrderItem(CartItem item)
    {
        var options = item.CartItemOptions
            .Select(cio => new OrderItemOption { OptionName = cio.Option.Name, Price = cio.Option.Price })
            .ToList();

        var unitPrice = item.ProductSize.Price + options.Sum(o => o.Price);

        return new OrderItem
        {
            ProductId = item.ProductSize.ProductId,
            ProductName = item.ProductSize.Product.Name,
            SizeName = item.ProductSize.Name,
            UnitPrice = unitPrice,
            Quantity = item.Quantity,
            LineTotal = unitPrice * item.Quantity,
            OrderItemOptions = options
        };
    }
    private static OrderDto ToDto(Order order)
    {
        var items = order.OrderItems
            .Select(oi => new OrderItemDto(
                oi.Id, oi.ProductName, oi.SizeName, oi.UnitPrice, oi.Quantity, oi.LineTotal,
                oi.OrderItemOptions.Select(o => new OrderItemOptionDto(o.OptionName, o.Price)).ToList()))
            .ToList();

        return new OrderDto(order.Id, order.OrderNumber, order.Status.ToString(), order.TotalAmount, order.CreatedAt, items);
    }

    private static string GenerateOrderNumber()
    {
        return $"BA-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
    }

    public async Task<OrderDto?> GetByIyzicoPaymentIdAsync(string iyzicoPaymentId)
    {
        var order = await _orderRepository.GetByIyzicoPaymentIdAsync(iyzicoPaymentId);
        return order == null ? null : ToDto(order);
    }
}
