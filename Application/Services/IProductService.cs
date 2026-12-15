using Application.DTOs;

namespace Application.Services;

public interface IProductService
{
    Task AddProduct(AddProduct product);
    Task<bool> UpdateProduct(ProductDto product);
    Task<bool> DeleteProduct(int id);
    Task<ProductDto?> GetProduct(int id);
    Task<List<ProductDto>> GetProducts();
}
