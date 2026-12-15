using Application.DTOs;

namespace Application.Services;

public interface ICategoryService
{
    Task AddCategory(AddCategory category);
    Task<bool> UpdateCategory(CategoryDto category);
    Task<bool> DeleteCategory(int id);
    Task<CategoryDto?> GetCategory(int id);
    Task<List<CategoryDto>> GetCategories();
}
