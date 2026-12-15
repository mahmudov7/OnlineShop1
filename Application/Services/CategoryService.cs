using Application.DTOs;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class CategoryService(ICategoryRepository repository) : ICategoryService
{
    public async Task AddCategory(AddCategory category)
    {
        var entity = new Category { Name = category.Name };
        await repository.AddCategory(entity);
    }

    public async Task<bool> DeleteCategory(int id)
    {
        return await repository.DeleteCategory(id);
    }

    public async Task<List<CategoryDto>> GetCategories()
    {
        var categories = await repository.GetCategories();
        return categories
            .Select(x => new CategoryDto { Id = x.Id, Name = x.Name })
            .ToList();
    }

    public async Task<CategoryDto?> GetCategory(int id)
    {
        var category = await repository.GetCategory(id);
        if (category is null)
            return null;

        return new CategoryDto { Id = category.Id, Name = category.Name };
    }

    public async Task<bool> UpdateCategory(CategoryDto category)
    {
        var entity = new Category { Id = category.Id, Name = category.Name };
        return await repository.UpdateCategory(entity);
    }
}
