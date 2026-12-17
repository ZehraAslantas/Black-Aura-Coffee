using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Exceptions;
using BlackAuraCoffee.Api.External;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace BlackAuraCoffee.Tests;

public class AssistantServiceTests
{
    private readonly Mock<IAiChatService> _aiChatService = new();
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<IOrderRepository> _orderRepository = new();
    private readonly Mock<IAssistantUsageRepository> _usageRepository = new();

    private AssistantService CreateService()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Assistant:DailyMessageLimit"] = "20",
                ["Assistant:MaxMessageLength"] = "500"
            })
            .Build();

        return new AssistantService(
            _aiChatService.Object,
            _productRepository.Object,
            _orderRepository.Object,
            _usageRepository.Object,
            configuration,
            NullLogger<AssistantService>.Instance);
    }

    private static Product CreateProduct(int id, string name)
    {
        return new Product
        {
            Id = id,
            Name = name,
            CategoryId = 4,
            IsAvailable = true,
            Category = new Category { Id = 4, Name = "Tatlılar" },
            Sizes = new List<ProductSize> { new() { Name = "Standart", Price = 200 } }
        };
    }

    private void SetupMenuAndHistory(int usedToday)
    {
        _usageRepository
            .Setup(r => r.CountSinceAsync(It.IsAny<int>(), It.IsAny<DateTime>()))
            .ReturnsAsync(usedToday);

        _productRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Product>
            {
                CreateProduct(1, "Tiramisu"),
                CreateProduct(2, "San Sebastian Cheesecake"),
                CreateProduct(3, "Ekler")
            });

        _orderRepository
            .Setup(r => r.GetByUserIdAsync(It.IsAny<int>()))
            .ReturnsAsync(new List<Order>
            {
                new() { OrderItems = new List<OrderItem> { new() { ProductName = "San Sebastian Cheesecake" } } }
            });
    }

    [Fact]
    public async Task ChatAsync_MesajBossa_BadRequestFirlatir()
    {
        var service = CreateService();
        var request = new AssistantChatRequestDto("   ", null);

        await Assert.ThrowsAsync<BadRequestException>(() => service.ChatAsync(1, request));

        _aiChatService.Verify(a => a.GenerateReplyAsync(It.IsAny<string>(), It.IsAny<List<AiChatMessage>>()), Times.Never);
    }

    [Fact]
    public async Task ChatAsync_MesajCokUzunsa_BadRequestFirlatir()
    {
        var service = CreateService();
        var request = new AssistantChatRequestDto(new string('a', 501), null);

        await Assert.ThrowsAsync<BadRequestException>(() => service.ChatAsync(1, request));

        _aiChatService.Verify(a => a.GenerateReplyAsync(It.IsAny<string>(), It.IsAny<List<AiChatMessage>>()), Times.Never);
    }

    [Fact]
    public async Task ChatAsync_GunlukLimitDolduysa_TooManyRequestsFirlatir()
    {
        _usageRepository
            .Setup(r => r.CountSinceAsync(It.IsAny<int>(), It.IsAny<DateTime>()))
            .ReturnsAsync(20);
        var service = CreateService();
        var request = new AssistantChatRequestDto("Tatlı öner", null);

        await Assert.ThrowsAsync<TooManyRequestsException>(() => service.ChatAsync(1, request));

        _aiChatService.Verify(a => a.GenerateReplyAsync(It.IsAny<string>(), It.IsAny<List<AiChatMessage>>()), Times.Never);
    }

    [Fact]
    public async Task ChatAsync_GeminiBasarisizsa_KotaDusmez()
    {
        SetupMenuAndHistory(usedToday: 5);
        _aiChatService
            .Setup(a => a.GenerateReplyAsync(It.IsAny<string>(), It.IsAny<List<AiChatMessage>>()))
            .ReturnsAsync(new AiChatResult(false, null, "Asistan şu an yoğun."));
        var service = CreateService();

        var result = await service.ChatAsync(1, new AssistantChatRequestDto("Tatlı öner", null));

        Assert.Equal("Asistan şu an yoğun.", result.Reply);
        Assert.Equal(15, result.RemainingMessages);
        Assert.Empty(result.SuggestedProducts);
        _usageRepository.Verify(r => r.AddAsync(It.IsAny<AssistantUsage>()), Times.Never);
    }

    [Fact]
    public async Task ChatAsync_GeminiBasariliysa_KotaBirDuserVeKaydedilir()
    {
        SetupMenuAndHistory(usedToday: 5);
        _aiChatService
            .Setup(a => a.GenerateReplyAsync(It.IsAny<string>(), It.IsAny<List<AiChatMessage>>()))
            .ReturnsAsync(new AiChatResult(true, "Ekler öneririm.", null));
        var service = CreateService();

        var result = await service.ChatAsync(1, new AssistantChatRequestDto("Tatlı öner", null));

        Assert.Equal(14, result.RemainingMessages);
        _usageRepository.Verify(r => r.AddAsync(It.Is<AssistantUsage>(u => u.UserId == 1)), Times.Once);
    }

    [Fact]
    public async Task ChatAsync_OnerilenUrunler_GecmisSiparisleriIcermezVeSiraliGelir()
    {
        SetupMenuAndHistory(usedToday: 0);
        _aiChatService
            .Setup(a => a.GenerateReplyAsync(It.IsAny<string>(), It.IsAny<List<AiChatMessage>>()))
            .ReturnsAsync(new AiChatResult(true, "Daha önce San Sebastian Cheesecake denediniz. Tiramisu ya da Ekler öneririm.", null));
        var service = CreateService();

        var result = await service.ChatAsync(1, new AssistantChatRequestDto("Tatlı öner", null));

        Assert.Equal(new[] { "Tiramisu", "Ekler" }, result.SuggestedProducts.Select(p => p.Name));
    }
}