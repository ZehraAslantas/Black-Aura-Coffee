using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services.Interfaces;

namespace BlackAuraCoffee.Api.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();

            return categories
                .Select(c => new CategoryDto(c.Id, c.Name, c.Description, c.ImageUrl))
                .ToList();
        }
    }
}
