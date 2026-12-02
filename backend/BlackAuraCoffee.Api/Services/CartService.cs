using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Exceptions;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services.Interfaces;

namespace BlackAuraCoffee.Api.Services;

public class CartService : ICartService
{
    private const int MaxQuantityPerItem = 10;

    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;


    public CartService(ICartRepository cartRepository, IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<CartDto> GetCartAsync(int userId)
    {
        var cartItems = await _cartRepository.GetByUserIdAsync(userId);
        var items = cartItems.Select(ToDto).ToList();
        var totalAmount = items.Sum(i => i.LineTotal);
        return new CartDto(items, totalAmount);
    }

    public async Task<CartDto> AddItemAsync(int userId, AddCartItemRequestDto request)
    {
        var size = await _productRepository.GetSizeByIdAsync(request.ProductSizeId);
        if (size == null)
        {
            throw new NotFoundException("Ürün boyutu bulunamadı.");
        }

        if (!size.Product.IsAvailable)
        {
            throw new BadRequestException("Bu ürün şu anda satışta değil.");
        }

        var optionIds = request.OptionIds.Distinct().OrderBy(id => id).ToList();
        var allowedOptionIds = size.Product.ProductOptions.Select(po => po.OptionId).ToList();
        if (optionIds.Any(id => !allowedOptionIds.Contains(id)))
        {
            throw new BadRequestException("Seçilen seçenek bu ürün için geçerli değil.");
        }

        var cartItems = await _cartRepository.GetByUserIdAsync(userId);
        var existing = cartItems.FirstOrDefault(ci =>
            ci.ProductSizeId == request.ProductSizeId &&
            ci.CartItemOptions.Select(cio => cio.OptionId).OrderBy(id => id).SequenceEqual(optionIds));

        var newQuantity = (existing?.Quantity ?? 0) + request.Quantity;
        CheckQuantity(size.Product, newQuantity);

        if (existing != null)
        {
            existing.Quantity = newQuantity;
            await _cartRepository.SaveChangesAsync();
        }
        else
        {
            var cartItem = new CartItem
            {
                UserId = userId,
                ProductSizeId = request.ProductSizeId,
                Quantity = request.Quantity,
                CartItemOptions = optionIds.Select(id => new CartItemOption { OptionId = id }).ToList()
            };
            await _cartRepository.AddAsync(cartItem);
        }

        return await GetCartAsync(userId);
    }

    public async Task<CartDto> UpdateQuantityAsync(int userId, int cartItemId, int quantity)
    {
        var cartItem = await GetOwnedItemAsync(userId, cartItemId);
        CheckQuantity(cartItem.ProductSize.Product, quantity);

        cartItem.Quantity = quantity;
        await _cartRepository.SaveChangesAsync();

        return await GetCartAsync(userId);
    }

    public async Task<CartDto> RemoveItemAsync(int userId, int cartItemId)
    {
        var cartItem = await GetOwnedItemAsync(userId, cartItemId);
        await _cartRepository.RemoveAsync(cartItem);

        return await GetCartAsync(userId);
    }

    public async Task ClearAsync(int userId)
    {
        var cartItems = await _cartRepository.GetByUserIdAsync(userId);
        if (cartItems.Count > 0)
        {
            await _cartRepository.RemoveRangeAsync(cartItems);
        }
    }

    private async Task<CartItem> GetOwnedItemAsync(int userId, int cartItemId)
    {
        var cartItem = await _cartRepository.GetByIdAsync(cartItemId);
        if (cartItem == null || cartItem.UserId != userId)
        {
            throw new NotFoundException("Sepet satırı bulunamadı.");
        }
        return cartItem;
    }

    private static void CheckQuantity(Product product, int quantity)
    {
        if (quantity < 1 || quantity > MaxQuantityPerItem)
        {
            throw new BadRequestException($"Adet 1 ile {MaxQuantityPerItem} arasında olmalıdır.");
        }

        if (product.StockQuantity != null && quantity > product.StockQuantity)
        {
            throw new BadRequestException("Yeterli stok yok.");
        }
    }

    private static CartItemDto ToDto(CartItem ci)
    {
        var options = ci.CartItemOptions
            .Select(cio => new ProductOptionDto(cio.Option.Id, cio.Option.Name, cio.Option.Price))
            .ToList();

        var unitPrice = ci.ProductSize.Price + options.Sum(o => o.Price);
        var lineTotal = unitPrice * ci.Quantity;

        return new CartItemDto(
            ci.Id,
            ci.ProductSize.ProductId,
            ci.ProductSize.Product.Name,
            ci.ProductSize.Product.ImageUrl,
            ci.ProductSize.Name,
            options,
            unitPrice,
            ci.Quantity,
            lineTotal);
    }
}