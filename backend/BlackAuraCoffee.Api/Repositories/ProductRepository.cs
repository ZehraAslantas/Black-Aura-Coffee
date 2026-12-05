using BlackAuraCoffee.Api.Data;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlackAuraCoffee.Api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetByCategoryIdAsync(int categoryId)
    {
        return await _context.Products
             .Where(p => p.CategoryId == categoryId)
             .Include(p => p.Sizes)
             .Include(p => p.ProductOptions)
             .ThenInclude(po => po.Option)
             .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Sizes)
            .Include(p => p.ProductOptions)
            .ThenInclude(po => po.Option)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<ProductSize?> GetSizeByIdAsync(int productSizeId)
    {
        return await _context.ProductSizes
            .Include(ps => ps.Product)
                .ThenInclude(p => p.ProductOptions)
            .FirstOrDefaultAsync(ps => ps.Id == productSizeId);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
