using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Entities;

namespace BlackAuraCoffee.Api.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetAllAsync();
    }
}
