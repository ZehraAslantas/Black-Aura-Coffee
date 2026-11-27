using BlackAuraCoffee.Api.Entities;

namespace BlackAuraCoffee.Api.Repositories.Interfaces;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
}
