using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Exceptions;
using BlackAuraCoffee.Api.External;
using BlackAuraCoffee.Api.Hubs;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace BlackAuraCoffee.Api.Services;

public class PaymentService : IPaymentService
{
    private readonly ICartRepository _cartRepository;
    private readonly IUserRepository _userRepository;
    private readonly IOrderService _orderService;
    private readonly IIyzicoService _iyzicoService;
    private readonly IHubContext<OrderHub> _hubContext;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(ICartRepository cartRepository, IUserRepository userRepository, IOrderService orderService, IIyzicoService iyzicoService, IHubContext<OrderHub> hubContext, ILogger<PaymentService> logger)
    {
        _cartRepository = cartRepository;
        _userRepository = userRepository;
        _orderService = orderService;
        _iyzicoService = iyzicoService;
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task<string> StartCheckoutAsync(int userId, string ip, string callbackUrl)
    {
        var cartItems = await _cartRepository.GetByUserIdAsync(userId);

        if (cartItems.Count == 0)
            throw new BadRequestException("Sepetiniz boş.");

        var productGroups = cartItems
            .GroupBy(ci => ci.ProductSize.ProductId)
            .Select(g => new { Product = g.First().ProductSize.Product, Quantity = g.Sum(ci => ci.Quantity) });

        foreach (var group in productGroups)
        {
            if (!group.Product.IsAvailable)
                throw new BadRequestException($"{group.Product.Name} şu anda satışta değil.");

            if (group.Product.StockQuantity.HasValue && group.Product.StockQuantity.Value < group.Quantity)
                throw new BadRequestException($"{group.Product.Name} için yeterli stok yok.");
        }

        var basketItems = cartItems.Select(ci =>
        {
            var unitPrice = ci.ProductSize.Price + ci.CartItemOptions.Sum(o => o.Option.Price);
            return new IyzicoBasketItem(
                ci.Id.ToString(),
                $"{ci.ProductSize.Product.Name} ({ci.ProductSize.Name})",
                unitPrice * ci.Quantity);
        }).ToList();

        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new NotFoundException("Kullanıcı bulunamadı.");

        var request = new IyzicoCheckoutRequest(
            userId.ToString(),
            basketItems.Sum(i => i.Price),
            new IyzicoBuyer(user.Id, user.FirstName, user.LastName, user.Email, user.Phone),
            basketItems,
            callbackUrl,
            ip);

        var result = await _iyzicoService.InitializeCheckoutAsync(request);

        if (!result.IsSuccess)
            throw new BadRequestException($"Ödeme başlatılamadı: {result.ErrorMessage}");

        return result.PaymentPageUrl!;
    }

    public async Task<OrderDto> HandleCallbackAsync(string token, string ip)
    {
        var payment = await _iyzicoService.RetrievePaymentAsync(token);

        if (!payment.IsSuccess || payment.PaymentId == null)
        {
            _logger.LogWarning("Kullanıcı {UserId} için ödeme {PaymentId} başarısız oldu. Sebep: {ErrorMessage}", payment.BasketId, payment.PaymentId, payment.ErrorMessage);
            throw new BadRequestException("Ödeme başarısız oldu.");
        }

        var existingOrder = await _orderService.GetByIyzicoPaymentIdAsync(payment.PaymentId);
        if (existingOrder != null)
            return existingOrder;

        if (!int.TryParse(payment.BasketId, out var userId))
        {
            await _iyzicoService.CancelPaymentAsync(payment.PaymentId, ip);
            throw new BadRequestException("Ödeme bilgisi doğrulanamadı. Ödemeniz iade edildi.");
        }
        try
        {
            var order = await _orderService.CreateOrderAsync(userId, payment.PaymentId, payment.PaidPrice);
            await _hubContext.Clients.Group(OrderHub.CashiersGroup)
                .SendAsync("NewOrder", new { order.Id, order.OrderNumber });
            return order;
        }
        catch (BadRequestException ex)
        {
            var refunded = await _iyzicoService.CancelPaymentAsync(payment.PaymentId, ip);
            if (!refunded)
            {
                _logger.LogError("Kullanıcı {UserId} için sipariş oluşturulamadı ve ödeme {PaymentId} iade EDİLEMEDİ. Tutar: {PaidPrice}, Sebep: {Reason}", userId, payment.PaymentId, payment.PaidPrice, ex.Message);
                throw new BadRequestException($"{ex.Message} Ödemenizin iadesi sırasında bir sorun oluştu, lütfen bizimle iletişime geçin.");
            }

            _logger.LogWarning("Kullanıcı {UserId} için sipariş oluşturulamadı, ödeme {PaymentId} iade edildi. Tutar: {PaidPrice}, Sebep: {Reason}", userId, payment.PaymentId, payment.PaidPrice, ex.Message);
            throw new BadRequestException($"{ex.Message} Ödemeniz iade edildi.");
        }
        catch (DbUpdateException)
        {
            var existing = await _orderService.GetByIyzicoPaymentIdAsync(payment.PaymentId);
            if (existing != null)
                return existing;
            throw;
        }
    }

}