using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Entities.Enums;
using BlackAuraCoffee.Api.Exceptions;
using BlackAuraCoffee.Api.External;
using BlackAuraCoffee.Api.Hubs;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;


namespace BlackAuraCoffee.Api.Services;

public class OrderService : IOrderService
{
    private readonly ICartRepository _cartRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IIyzicoService _iyzicoService;
    private readonly IHubContext<OrderHub> _hubContext;
    private readonly ILogger<OrderService> _logger;

    public OrderService(ICartRepository cartRepository, IOrderRepository orderRepository, IIyzicoService iyzicoService, IHubContext<OrderHub> hubContext, ILogger<OrderService> logger)
    {
        _cartRepository = cartRepository;
        _orderRepository = orderRepository;
        _iyzicoService = iyzicoService;
        _hubContext = hubContext;
        _logger = logger;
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
            throw new BadRequestException("Ödeme sırasında sepetinizin tutarı değişti (fiyat güncellemesi ya da sepette değişiklik). Lütfen sepetinizi kontrol edip tekrar deneyin.");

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
        try
        {
            await _orderRepository.CreateAsync(order, cartItems);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new BadRequestException("Siz ödeme yaparken sepetinizdeki bir ürünün stoğu değişti.");
        }
         _logger.LogInformation("Sipariş {OrderId} ({OrderNumber}) oluşturuldu. Kullanıcı: {UserId}, Ödeme: {IyzicoPaymentId}", order.Id, order.OrderNumber, userId, iyzicoPaymentId);
        foreach (var group in productGroups)
        {
            if (group.Product.StockQuantity == 0)
                _logger.LogWarning("Ürün {ProductId} ({ProductName}) stoğu 0'a düştü", group.Product.Id, group.Product.Name);
        }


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

    public async Task CancelOrderAsync(int orderId, int userId, bool isStaff, string ip)
    {
        var order = await _orderRepository.GetByIdForCancelAsync(orderId);

        if (order == null || (!isStaff && order.UserId != userId))
            throw new NotFoundException("Sipariş bulunamadı.");

        var canCancel = isStaff
            ? order.Status == OrderStatus.Paid || order.Status == OrderStatus.Preparing
            : order.Status == OrderStatus.Paid;

        if (!canCancel)
            throw new BadRequestException("Bu sipariş artık iptal edilemez.");

        if (order.Payment != null)
        {
            var refunded = await _iyzicoService.CancelPaymentAsync(order.Payment.IyzicoPaymentId, ip);
            if (!refunded)
            {
                _logger.LogWarning("Sipariş {OrderId} için iade başarısız oldu. Ödeme: {IyzicoPaymentId}, Kullanıcı: {UserId}", order.Id, order.Payment.IyzicoPaymentId, userId);
                throw new BadRequestException("İade işlemi başarısız oldu. Lütfen tekrar deneyin.");
            }
            order.Payment.Status = PaymentStatus.Refunded;
            order.Payment.RefundedAt = DateTime.UtcNow;

        }

        foreach (var item in order.OrderItems)
        {
            if (item.Product?.StockQuantity != null)
                item.Product.StockQuantity += item.Quantity;
        }

        order.Status = OrderStatus.Cancelled;
        order.CancelledByUserId = userId;
        order.CancelledAt = DateTime.UtcNow;

        await _orderRepository.SaveChangesAsync();
        _logger.LogInformation("Sipariş {OrderId} ({OrderNumber}) iptal edildi. İptal eden: {UserId} ({CancelledBy})", order.Id, order.OrderNumber, userId, isStaff ? "Kasa" : "Müşteri");
        await _hubContext.Clients.Group(OrderHub.CashiersGroup)
        .SendAsync("OrderCancelled", new { order.Id, order.OrderNumber });
    }
}
