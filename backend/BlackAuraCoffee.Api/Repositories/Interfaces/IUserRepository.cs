using BlackAuraCoffee.Api.Entities;

namespace BlackAuraCoffee.Api.Repositories.Interfaces;

public interface IUserRepository 
{
    Task<bool> ExistByEmailAsync(string email);
    Task<bool> ExistByPhoneAsync(string phone);
    Task<User?> GetByPhoneAsync(string phone);
    Task AddAsync(User user);
    Task<User?> GetByIdAsync(int id);
}
