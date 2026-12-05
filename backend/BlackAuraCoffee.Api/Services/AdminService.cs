using BlackAuraCoffee.Api.Exceptions;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services.Interfaces;

namespace BlackAuraCoffee.Api.Services;

public class AdminService : IAdminService
{
    private readonly IProductRepository _productRepository;

    public AdminService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task SetAvailabilityAsync(int productId, bool isAvailable)
    {
        var product = await _productRepository.GetByIdAsync(productId)
            ?? throw new NotFoundException("Ürün Bulunamadı.");

        product.IsAvailable = isAvailable;

        await _productRepository.SaveChangesAsync();
    }
    public async Task UpdateStockAsync(int productId, int stockQuantity)
    {
        var product = await _productRepository.GetByIdAsync(productId) 
            ?? throw new NotFoundException("Ürün Bulunamadı.");

        if(product.StockQuantity == null)
        {
            throw new BadRequestException("Bu ürünün stoğu takip edilmiyor");
        }
        product.StockQuantity = stockQuantity;
         await _productRepository.SaveChangesAsync();
    }
    public async Task UpdatePriceAsync(int sizeId, decimal price)
    {
        var size = await _productRepository.GetSizeByIdAsync(sizeId)
            ?? throw new NotFoundException("Ürün boyutu bulunamadı.");
         size.Price = price;
        await _productRepository.SaveChangesAsync();
    }

}