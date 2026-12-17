using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Entities.Enums;
using BlackAuraCoffee.Api.Exceptions;
using BlackAuraCoffee.Api.External;
using BlackAuraCoffee.Api.Hubs;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Microsoft.EntityFrameworkCore;

namespace BlackAuraCoffee.Tests;

public class OrderServiceTests
{
    private readonly Mock<ICartRepository> _cartRepository = new();
    private readonly Mock<IOrderRepository> _orderRepository = new();
    private readonly Mock<IIyzicoService> _iyzicoService = new();
    private readonly Mock<IHubContext<OrderHub>> _hubContext = new();
    private readonly Mock<IClientProxy> _clientProxy = new();

    public OrderServiceTests()
    {
        var clients = new Mock<IHubClients>();
        clients.Setup(c => c.Group(It.IsAny<string>())).Returns(_clientProxy.Object);
        _hubContext.Setup(h => h.Clients).Returns(clients.Object);
    }

    private OrderService CreateService()
    {
        return new OrderService(
            _cartRepository.Object,
            _orderRepository.Object,
            _iyzicoService.Object,
            _hubContext.Object,
            NullLogger<OrderService>.Instance);
    }

    private Order SetupOrder(OrderStatus status, int userId = 7, int? stock = 3)
    {
        var order = new Order
        {
            Id = 42,
            OrderNumber = "BA-TEST-42",
            UserId = userId,
            Status = status,
            Payment = new Payment { IyzicoPaymentId = "pay-1", Amount = 200 },
            OrderItems = new List<OrderItem>
            {
                new() { Quantity = 2, Product = new Product { Name = "Tiramisu", StockQuantity = stock } }
            }
        };

        _orderRepository.Setup(r => r.GetByIdForCancelAsync(42)).ReturnsAsync(order);
        return order;
    }

    [Fact]
    public async Task CancelOrderAsync_MusteriOdenmisSiparisiIptalEderse_IadeYapilirVeStokGeriEklenir()
    {
        var order = SetupOrder(OrderStatus.Paid);
        _iyzicoService.Setup(i => i.CancelPaymentAsync("pay-1", It.IsAny<string>())).ReturnsAsync(true);
        var service = CreateService();

        await service.CancelOrderAsync(42, userId: 7, isStaff: false, ip: "127.0.0.1");

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(PaymentStatus.Refunded, order.Payment!.Status);
        Assert.Equal(5, order.OrderItems.First().Product!.StockQuantity);
        _orderRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_MusteriHazirlananSiparisiIptalEderse_BadRequestFirlatir()
    {
        SetupOrder(OrderStatus.Preparing);
        var service = CreateService();

        await Assert.ThrowsAsync<BadRequestException>(() => service.CancelOrderAsync(42, userId: 7, isStaff: false, ip: "127.0.0.1"));

        _iyzicoService.Verify(i => i.CancelPaymentAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CancelOrderAsync_KasaHazirlananSiparisiIptalEdebilir()
    {
        var order = SetupOrder(OrderStatus.Preparing);
        _iyzicoService.Setup(i => i.CancelPaymentAsync(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(true);
        var service = CreateService();

        await service.CancelOrderAsync(42, userId: 99, isStaff: true, ip: "127.0.0.1");

        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public async Task CancelOrderAsync_BaskasininSiparisiniIptalEtmeyeCalisirsa_NotFoundFirlatir()
    {
        SetupOrder(OrderStatus.Paid, userId: 7);
        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() => service.CancelOrderAsync(42, userId: 8, isStaff: false, ip: "127.0.0.1"));
    }

    [Fact]
    public async Task CancelOrderAsync_IadeBasarisizsa_SiparisIptalEdilmez()
    {
        var order = SetupOrder(OrderStatus.Paid);
        _iyzicoService.Setup(i => i.CancelPaymentAsync(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(false);
        var service = CreateService();

        await Assert.ThrowsAsync<BadRequestException>(() => service.CancelOrderAsync(42, userId: 7, isStaff: false, ip: "127.0.0.1"));

        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Equal(3, order.OrderItems.First().Product!.StockQuantity);
        _orderRepository.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CancelOrderAsync_StokTakipEdilmeyenUrunde_StokNullKalir()
    {
        var order = SetupOrder(OrderStatus.Paid, stock: null);
        _iyzicoService.Setup(i => i.CancelPaymentAsync(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(true);
        var service = CreateService();

        await service.CancelOrderAsync(42, userId: 7, isStaff: false, ip: "127.0.0.1");

        Assert.Null(order.OrderItems.First().Product!.StockQuantity);
    }
    private void SetupCart(decimal price = 220, int? stock = 1)
    {
        var product = new Product { Id = 1, Name = "Tiramisu", IsAvailable = true, StockQuantity = stock };
        var size = new ProductSize { Id = 10, ProductId = 1, Name = "Standart", Price = price, Product = product };

        _cartRepository
            .Setup(r => r.GetByUserIdAsync(7))
            .ReturnsAsync(new List<CartItem> { new() { UserId = 7, ProductSizeId = 10, Quantity = 1, ProductSize = size } });
    }

    [Fact]
    public async Task CreateOrderAsync_KayitSirasindaStokCakismasiOlursa_BadRequestFirlatir()
    {
        SetupCart();
        _orderRepository
            .Setup(r => r.CreateAsync(It.IsAny<Order>(), It.IsAny<List<CartItem>>()))
            .ThrowsAsync(new DbUpdateConcurrencyException());
        var service = CreateService();

        await Assert.ThrowsAsync<BadRequestException>(() => service.CreateOrderAsync(7, "pay-1", 220));
    }

    [Fact]
    public async Task CreateOrderAsync_OdenenTutarSepettenFarkliysa_BadRequestFirlatir()
    {
        SetupCart(price: 220);
        var service = CreateService();

        await Assert.ThrowsAsync<BadRequestException>(() => service.CreateOrderAsync(7, "pay-1", 200));

        _orderRepository.Verify(r => r.CreateAsync(It.IsAny<Order>(), It.IsAny<List<CartItem>>()), Times.Never);
    }

    [Fact]
    public async Task CreateOrderAsync_BasariliysaStokDuser()
    {
        SetupCart(stock: 1);
        var service = CreateService();

        var result = await service.CreateOrderAsync(7, "pay-1", 220);

        Assert.Equal(220, result.TotalAmount);
        _orderRepository.Verify(r => r.CreateAsync(
            It.Is<Order>(o => o.UserId == 7 && o.Payment!.IyzicoPaymentId == "pay-1"),
            It.IsAny<List<CartItem>>()), Times.Once);
    }
}