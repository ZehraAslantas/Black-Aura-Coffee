using BlackAuraCoffee.Api.Entities;

namespace BlackAuraCoffee.Api.Repositories.Interfaces;

public interface IOrderRepository
{
    Task<List<Order>> GetByUserIdAsync(int userId);
    Task<Order?> GetByIdAsync(int id);
    Task CreateAsync(Order order, List<CartItem> cartItems);
    Task<Order?> GetByIyzicoPaymentIdAsync(string iyzicoPaymentId);
    Task SaveChangesAsync();
    Task<List<Order>> GetActiveOrdersAsync();
    Task<Order?> GetByIdForCancelAsync(int id);
    Task<List<Order>> GetByDateRangeAsync(DateTime startUtc, DateTime endUtc);
 }
