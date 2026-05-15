using Dapper;
using EAM.Core.Entities;
using EAM.Core.Interfaces;
using EAM.Infrastructure.Data;

namespace EAM.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly DapperContext _context;

    public CategoryRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        using var db = _context.CreateConnection();
        return await db.QueryAsync<Category>(SqlQueries.Categories.GetAll);
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        using var db = _context.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Category>(SqlQueries.Categories.GetById, new { Id = id });
    }

    public async Task<int> CreateAsync(Category category)
    {
        using var db = _context.CreateConnection();
        return await db.QuerySingleAsync<int>(SqlQueries.Categories.Create, category);
    }

    public async Task<bool> UpdateAsync(Category category)
    {
        using var db = _context.CreateConnection();
        var rows = await db.ExecuteAsync(SqlQueries.Categories.Update, category);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _context.CreateConnection();
        var rows = await db.ExecuteAsync(SqlQueries.Categories.Delete, new { Id = id });
        return rows > 0;
    }
}
