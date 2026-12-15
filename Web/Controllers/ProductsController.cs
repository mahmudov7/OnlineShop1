using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(
    IProductService service,
    ILogger<ProductsController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetProducts()
    {
        logger.LogInformation("Getting all products");
        var products = await service.GetProducts();
        logger.LogInformation("Returned {Count} products", products.Count);
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        logger.LogInformation("Getting product with id {ProductId}", id);
        var product = await service.GetProduct(id);
        if (product is null)
        {
            logger.LogWarning("Product with id {ProductId} was not found", id);
            return NotFound($"Product with id {id} was not found.");
        }

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> AddProduct(AddProduct product)
    {
        logger.LogInformation(
            "Adding product {ProductName} (price {Price}, category {CategoryId})",
            product.Name, product.Price, product.CategoryId);
        try
        {
            await service.AddProduct(product);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to add product {ProductName}", product.Name);
            throw;
        }

        logger.LogInformation("Product {ProductName} added", product.Name);
        return Ok("Added new product.");
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProduct(ProductDto product)
    {
        logger.LogInformation("Updating product with id {ProductId}", product.Id);
        var updated = await service.UpdateProduct(product);
        if (!updated)
        {
            logger.LogWarning("Cannot update: product with id {ProductId} was not found", product.Id);
            return NotFound($"Product with id {product.Id} was not found.");
        }

        logger.LogInformation("Product with id {ProductId} updated", product.Id);
        return Ok("Product updated.");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        logger.LogInformation("Deleting product with id {ProductId}", id);
        var deleted = await service.DeleteProduct(id);
        if (!deleted)
        {
            logger.LogWarning("Cannot delete: product with id {ProductId} was not found", id);
            return NotFound($"Product with id {id} was not found.");
        }

        logger.LogInformation("Product with id {ProductId} deleted", id);
        return Ok("Product deleted.");
    }
}
