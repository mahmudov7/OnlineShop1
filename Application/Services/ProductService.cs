using Application.DTOs;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class ProductService(IProductRepository repository) : IProductService
{
    public async Task AddProduct(AddProduct product)
    {
        var entity = new Product
        {
            Name = product.Name,
            Price = product.Price,
            CategoryId = product.CategoryId
        };
        await repository.AddProduct(entity);
    }

    public async Task<bool> DeleteProduct(int id)
    {
        return await repository.DeleteProduct(id);
    }

    public async Task<ProductDto?> GetProduct(int id)
    {
        var product = await repository.GetProduct(id);
        if (product is null)
            return null;

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            CategoryId = product.CategoryId
        };
    }

    public async Task<List<ProductDto>> GetProducts()
    {
        var products = await repository.GetProducts();
        return products
            .Select(x => new ProductDto
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                CategoryId = x.CategoryId
            })
            .ToList();
    }

    public async Task<bool> UpdateProduct(ProductDto product)
    {
        var entity = new Product
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            CategoryId = product.CategoryId
        };
        return await repository.UpdateProduct(entity);
    }
}
