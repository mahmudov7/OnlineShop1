using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class ProductRepository(ApplicationDbContext context) : IProductRepository
{
    public async Task AddProduct(Product product)
    {
        await using var con = context.Connection();
        await con.OpenAsync();
        const string sql =
            "insert into products (name, price, categoryid) values (@Name, @Price, @CategoryId)";
        await con.ExecuteAsync(sql, new { product.Name, product.Price, product.CategoryId });
    }

    public async Task<bool> DeleteProduct(int id)
    {
        await using var con = context.Connection();
        await con.OpenAsync();
        const string sql = "delete from products where id = @id";
        return await con.ExecuteAsync(sql, new { id }) > 0;
    }

    public async Task<Product?> GetProduct(int id)
    {
        await using var con = context.Connection();
        await con.OpenAsync();
        const string sql = "select * from products where id = @id";
        return await con.QueryFirstOrDefaultAsync<Product>(sql, new { id });
    }

    public async Task<List<Product>> GetProducts()
    {
        await using var con = context.Connection();
        await con.OpenAsync();
        const string sql = "select * from products";
        var products = await con.QueryAsync<Product>(sql);
        return products.ToList();
    }

    public async Task<bool> UpdateProduct(Product product)
    {
        await using var con = context.Connection();
        await con.OpenAsync();
        const string sql =
            "update products set name = @Name, price = @Price, categoryid = @CategoryId where id = @Id";
        return await con.ExecuteAsync(sql,
            new { product.Name, product.Price, product.CategoryId, product.Id }) > 0;
    }
}
