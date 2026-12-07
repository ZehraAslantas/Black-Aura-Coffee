using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Entities.Enums;

namespace BlackAuraCoffee.Api.Repositories.Interfaces;

public interface IUserRepository 
{
    Task<bool> ExistByEmailAsync(string email);
    Task<bool> ExistByPhoneAsync(string phone);
    Task<User?> GetByPhoneAsync(string phone);
    Task AddAsync(User user);
    Task<User?> GetByIdAsync(int id);
    Task<List<User>> GetByRoleAsync(UserRole role);
    Task SaveChangesAsync();
    Task<User?> GetByEmailAsync(string email);
}
