using BlackAuraCoffee.Api.Entities;

namespace BlackAuraCoffee.Api.Repositories.Interfaces
{
    public interface ICartRepository
    {
        Task<List<CartItem>> GetByUserIdAsync(int userId);
        Task<CartItem?> GetByIdAsync(int id);
        Task AddAsync(CartItem cartItem);
        Task RemoveAsync(CartItem cartItem);
        Task RemoveRangeAsync(List<CartItem> cartItems);
        Task SaveChangesAsync();

    }
}
