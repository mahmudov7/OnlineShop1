using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(
    ICategoryService service,
    ILogger<CategoriesController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetCategories()
    {
        logger.LogInformation("Getting all categories");
        var categories = await service.GetCategories();
        logger.LogInformation("Returned {Count} categories", categories.Count);
        return Ok(categories);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetCategory(int id)
    {
        logger.LogInformation("Getting category with id {CategoryId}", id);
        var category = await service.GetCategory(id);
        if (category is null)
        {
            logger.LogWarning("Category with id {CategoryId} was not found", id);
            return NotFound($"Category with id {id} was not found.");
        }

        return Ok(category);
    }

    [HttpPost]
    public async Task<IActionResult> AddCategory(AddCategory category)
    {
        logger.LogInformation("Adding category {CategoryName}", category.Name);
        try
        {
            await service.AddCategory(category);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to add category {CategoryName}", category.Name);
            throw;
        }

        logger.LogInformation("Category {CategoryName} added", category.Name);
        return Ok("Added new category.");
    }

    [HttpPut]
    public async Task<IActionResult> UpdateCategory(CategoryDto category)
    {
        logger.LogInformation("Updating category with id {CategoryId}", category.Id);
        var updated = await service.UpdateCategory(category);
        if (!updated)
        {
            logger.LogWarning("Cannot update: category with id {CategoryId} was not found", category.Id);
            return NotFound($"Category with id {category.Id} was not found.");
        }

        logger.LogInformation("Category with id {CategoryId} updated", category.Id);
        return Ok("Category updated.");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        logger.LogInformation("Deleting category with id {CategoryId}", id);
        var deleted = await service.DeleteCategory(id);
        if (!deleted)
        {
            logger.LogWarning("Cannot delete: category with id {CategoryId} was not found", id);
            return NotFound($"Category with id {id} was not found.");
        }

        logger.LogInformation("Category with id {CategoryId} deleted", id);
        return Ok("Category deleted.");
    }
}
