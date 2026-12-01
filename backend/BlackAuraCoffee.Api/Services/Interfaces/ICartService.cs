using BlackAuraCoffee.Api.DTOs;

namespace BlackAuraCoffee.Api.Services.Interfaces;

public interface ICartService
{
    Task<CartDto> GetCartAsync(int userId);
    Task<CartDto> AddItemAsync(int userId, AddCartItemRequestDto request);
    Task<CartDto> UpdateQuantityAsync(int userId, int cartItemId, int quantity);
    Task<CartDto> RemoveItemAsync(int userId, int cartItemId);
    Task ClearAsync(int userId);
}
