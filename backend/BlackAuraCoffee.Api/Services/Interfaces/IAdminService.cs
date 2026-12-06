using BlackAuraCoffee.Api.DTOs;

namespace BlackAuraCoffee.Api.Services.Interfaces;

public interface IAdminService
{
    Task SetAvailabilityAsync(int productId, bool isAvailable);
    Task UpdateStockAsync(int productId, int stockQuantity);
    Task UpdatePriceAsync(int sizeId, decimal price);
    Task<List<AdminProductDto>> GetAllProductsAsync();
    Task<AdminProductDto> CreateProductAsync(CreateProductRequestDto request);
}