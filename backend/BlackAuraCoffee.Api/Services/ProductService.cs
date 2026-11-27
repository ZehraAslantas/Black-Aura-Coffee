using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services.Interfaces;

namespace BlackAuraCoffee.Api.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    private static ProductDto ToDto(Product p)
    {
        var inStock = p.StockQuantity == null || p.StockQuantity > 0;

        var sizes = p.Sizes
            .Select(s => new ProductSizeDto(s.Id, s.Name, s.Label, s.Price))
            .ToList();

        var options = p.ProductOptions
            .Select(po => new ProductOptionDto(po.Option.Id, po.Option.Name, po.Option.Price))
            .ToList();

        return new ProductDto(p.Id, p.Name, p.Description, p.ImageUrl, inStock, sizes, options);
    }

    public async Task<List<ProductDto>?> GetByCategoryIdAsync(int categoryId)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId);
        if(category == null)
        {
            return null;
        }
        var products = await _productRepository.GetByCategoryIdAsync(categoryId);
            return products
            .Where(p => p.IsAvailable)
            .Select(ToDto)
            .ToList();

    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var products = await _productRepository.GetByIdAsync(id);
        if(products == null || !products.IsAvailable)
        {
            return null;
        }
        return ToDto(products);

    }
}
