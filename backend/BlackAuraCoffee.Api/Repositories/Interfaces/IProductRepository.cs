using BlackAuraCoffee.Api.Data;
using BlackAuraCoffee.Api.Entities;

namespace BlackAuraCoffee.Api.Repositories.Interfaces;

public interface IProductRepository 
{

    Task<Product?> GetByIdAsync(int id);
    Task<List<Product>> GetByCategoryIdAsync(int categoryId);
    Task<ProductSize?> GetSizeByIdAsync(int productSizeId);
    Task SaveChangesAsync();
    Task<List<Product>> GetAllAsync();
    Task<List<Option>> GetOptionsByIdsAsync(List<int> optionIds);
    Task AddAsync(Product product);
}
