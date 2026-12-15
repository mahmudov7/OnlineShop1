using Domain.Models;

namespace Domain.Interfaces;

public interface IProductRepository
{
    Task AddProduct(Product product);
    Task<bool> UpdateProduct(Product product);
    Task<bool> DeleteProduct(int id);
    Task<Product?> GetProduct(int id);
    Task<List<Product>> GetProducts();
}
