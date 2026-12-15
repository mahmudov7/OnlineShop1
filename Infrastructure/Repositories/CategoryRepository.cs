using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class CategoryRepository(ApplicationDbContext context) : ICategoryRepository
{
    public async Task AddCategory(Category category)
    {
        await using var con = context.Connection();
        await con.OpenAsync();
        const string sql = "insert into categories (name) values (@Name)";
        await con.ExecuteAsync(sql, new { category.Name });
    }

    public async Task<bool> DeleteCategory(int id)
    {
        await using var con = context.Connection();
        await con.OpenAsync();
        const string sql = "delete from categories where id = @id";
        return await con.ExecuteAsync(sql, new { id }) > 0;
    }

    public async Task<List<Category>> GetCategories()
    {
        await using var con = context.Connection();
        await con.OpenAsync();
        const string sql = "select * from categories";
        var categories = await con.QueryAsync<Category>(sql);
        return categories.ToList();
    }

    public async Task<Category?> GetCategory(int id)
    {
        await using var con = context.Connection();
        await con.OpenAsync();
        const string sql = "select * from categories where id = @id";
        return await con.QueryFirstOrDefaultAsync<Category>(sql, new { id });
    }

    public async Task<bool> UpdateCategory(Category category)
    {
        await using var con = context.Connection();
        await con.OpenAsync();
        const string sql = "update categories set name = @Name where id = @Id";
        return await con.ExecuteAsync(sql, new { category.Name, category.Id }) > 0;
    }
}
