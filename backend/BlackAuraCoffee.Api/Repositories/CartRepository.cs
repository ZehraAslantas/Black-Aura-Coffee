using BlackAuraCoffee.Api.Data;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlackAuraCoffee.Api.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly AppDbContext _context;

        public CartRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CartItem>> GetByUserIdAsync(int userId)
        {
            return await _context.CartItems
                .Where(ci => ci.UserId == userId)
                .Include(ci => ci.ProductSize)
                .ThenInclude(ps => ps.Product)
                .Include(ci => ci.CartItemOptions)
                .ThenInclude(cio => cio.Option)
                .ToListAsync();
        }
        public async Task<CartItem?> GetByIdAsync(int id)
        {
            return await _context.CartItems
                .Include(ci => ci.ProductSize)
                .ThenInclude(ps => ps.Product)
                .FirstOrDefaultAsync(ci => ci.Id == id);
        }
        public async Task AddAsync(CartItem cartItem)
        {
           await _context.CartItems.AddAsync(cartItem);
           await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(CartItem cartItem)
        {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveRangeAsync(List<CartItem> cartItems)
        {
            _context.CartItems.RemoveRange(cartItems); 
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
