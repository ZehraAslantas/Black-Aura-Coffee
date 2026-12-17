using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Exceptions;
using BlackAuraCoffee.Api.External;
using BlackAuraCoffee.Api.Hubs;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services;
using BlackAuraCoffee.Api.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace BlackAuraCoffee.Tests;

public class PaymentServiceTests
{
    private readonly Mock<ICartRepository> _cartRepository = new();
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IOrderService> _orderService = new();
    private readonly Mock<IIyzicoService> _iyzicoService = new();
    private readonly Mock<IHubContext<OrderHub>> _hubContext = new();
    private readonly Mock<IClientProxy> _clientProxy = new();

    public PaymentServiceTests()
    {
        var clients = new Mock<IHubClients>();
        clients.Setup(c => c.Group(It.IsAny<string>())).Returns(_clientProxy.Object);
        _hubContext.Setup(h => h.Clients).Returns(clients.Object);
    }

    private PaymentService CreateService()
    {
        return new PaymentService(
            _cartRepository.Object,
            _userRepository.Object,
            _orderService.Object,
            _iyzicoService.Object,
            _hubContext.Object,
            NullLogger<PaymentService>.Instance);
    }

    private void SetupSuccessfulPayment()
    {
        _iyzicoService
            .Setup(i => i.RetrievePaymentAsync("token"))
            .ReturnsAsync(new IyzicoPaymentResult(true, "pay-1", 220, "7", null));
        _orderService
            .Setup(o => o.GetByIyzicoPaymentIdAsync("pay-1"))
            .ReturnsAsync((OrderDto?)null);
    }

    [Fact]
    public async Task HandleCallbackAsync_OdemeBasarisizsa_SiparisOlusturulmaz()
    {
        _iyzicoService
            .Setup(i => i.RetrievePaymentAsync("token"))
            .ReturnsAsync(new IyzicoPaymentResult(false, null, 0, "7", "Kart reddedildi"));
        var service = CreateService();

        await Assert.ThrowsAsync<BadRequestException>(() => service.HandleCallbackAsync("token", "127.0.0.1"));

        _orderService.Verify(o => o.CreateOrderAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>()), Times.Never);
    }

    [Fact]
    public async Task HandleCallbackAsync_BasariliysaSiparisOlusurVeKasayaBildirilir()
    {
        SetupSuccessfulPayment();
        var order = new OrderDto(5, "BA-TEST-5", "Paid", 220, DateTime.UtcNow, new List<OrderItemDto>());
        _orderService.Setup(o => o.CreateOrderAsync(7, "pay-1", 220)).ReturnsAsync(order);
        var service = CreateService();

        var result = await service.HandleCallbackAsync("token", "127.0.0.1");

        Assert.Equal(5, result.Id);
        _clientProxy.Verify(c => c.SendCoreAsync("NewOrder", It.IsAny<object?[]>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleCallbackAsync_SiparisOlusturulamazsa_OdemeIadeEdilir()
    {
        SetupSuccessfulPayment();
        _orderService
            .Setup(o => o.CreateOrderAsync(7, "pay-1", 220))
            .ThrowsAsync(new BadRequestException("Siz ödeme yaparken sepetinizdeki bir ürünün stoğu değişti."));
        _iyzicoService.Setup(i => i.CancelPaymentAsync("pay-1", It.IsAny<string>())).ReturnsAsync(true);
        var service = CreateService();

        var exception = await Assert.ThrowsAsync<BadRequestException>(() => service.HandleCallbackAsync("token", "127.0.0.1"));

        Assert.Contains("Ödemeniz iade edildi", exception.Message);
        _iyzicoService.Verify(i => i.CancelPaymentAsync("pay-1", It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task HandleCallbackAsync_IadeDeBasarisizsa_KullaniciyaIletisimMesajiVerilir()
    {
        SetupSuccessfulPayment();
        _orderService
            .Setup(o => o.CreateOrderAsync(7, "pay-1", 220))
            .ThrowsAsync(new BadRequestException("Stok yok."));
        _iyzicoService.Setup(i => i.CancelPaymentAsync("pay-1", It.IsAny<string>())).ReturnsAsync(false);
        var service = CreateService();

        var exception = await Assert.ThrowsAsync<BadRequestException>(() => service.HandleCallbackAsync("token", "127.0.0.1"));

        Assert.Contains("iletişime geçin", exception.Message);
        Assert.DoesNotContain("iade edildi", exception.Message);
    }
}