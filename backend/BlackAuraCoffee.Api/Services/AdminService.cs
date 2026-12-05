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
}