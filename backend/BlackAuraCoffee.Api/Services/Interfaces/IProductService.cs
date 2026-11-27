using BlackAuraCoffee.Api.DTOs;

namespace BlackAuraCoffee.Api.Services.Interfaces;

public interface IProductService
{
    Task<List<ProductDto>?> GetByCategoryIdAsync(int categoryId);
    Task<ProductDto?> GetByIdAsync(int id);
}
