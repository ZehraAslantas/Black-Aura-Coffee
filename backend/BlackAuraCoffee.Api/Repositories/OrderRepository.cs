using BlackAuraCoffee.Api.Data;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Entities.Enums;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlackAuraCoffee.Api.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(Order order, List<CartItem> cartItems)
    {
        await _context.Orders.AddAsync(order);
        _context.CartItems.RemoveRange(cartItems);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Order>> GetActiveOrdersAsync()
    {
        return await _context.Orders
     .Where(o => o.Status == OrderStatus.Paid
              || o.Status == OrderStatus.Preparing
              || o.Status == OrderStatus.Ready)
     .Include(o => o.User)
     .Include(o => o.OrderItems)
         .ThenInclude(oi => oi.OrderItemOptions)
     .OrderBy(o => o.CreatedAt)
     .ToListAsync();

    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.OrderItemOptions)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<Order?> GetByIyzicoPaymentIdAsync(string iyzicoPaymentId)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.OrderItemOptions)
            .FirstOrDefaultAsync(o => o.Payment != null && o.Payment.IyzicoPaymentId == iyzicoPaymentId);
    }

    public async Task<List<Order>> GetByUserIdAsync(int userId)
    {
        return await _context.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.OrderItemOptions)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
    public async Task<Order?> GetByIdForCancelAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.Payment)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<List<Order>> GetByDateRangeAsync(DateTime startUtc, DateTime endUtc)
    {
       return await _context.Orders
            .Where(o => (o.CreatedAt >= startUtc && o.CreatedAt < endUtc))
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .ThenInclude(p => p.Category)
            .ToListAsync();
    }
}
