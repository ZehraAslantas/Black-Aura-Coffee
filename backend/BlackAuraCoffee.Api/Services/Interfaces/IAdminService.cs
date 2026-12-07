using BlackAuraCoffee.Api.DTOs;

namespace BlackAuraCoffee.Api.Services.Interfaces;

public interface IAdminService
{
    Task SetAvailabilityAsync(int productId, bool isAvailable);
    Task UpdateStockAsync(int productId, int stockQuantity);
    Task UpdatePriceAsync(int sizeId, decimal price);
    Task<List<AdminProductDto>> GetAllProductsAsync();
    Task<AdminProductDto> CreateProductAsync(CreateProductRequestDto request);
    Task<StaffDto> CreateStaffAsync(RegisterRequestDto request);
    Task<List<StaffDto>> GetStaffAsync();
    Task DeactivateStaffAsync(int id);
    Task ActivateStaffAsync(int id);
    Task ResetStaffPasswordAsync(int id, string newPassword);
    Task<DailyReportDto> GetDailyReportAsync(DateOnly date);
}