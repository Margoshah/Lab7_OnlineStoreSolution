using Lab5_OnlineStoreApi.Data;
using Lab5_OnlineStoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab5_OnlineStoreApi.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly StoreDbContext _db;

    public CategoryRepository(StoreDbContext db)
    {
        _db = db;
    }

    public Task<List<Category>> GetAllAsync() =>
        _db.Categories.AsNoTracking().Include(c => c.Products).OrderBy(c => c.Name).ToListAsync();

    public Task<Category?> GetByIdAsync(int id) =>
        _db.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);

    public Task<bool> HasProductsAsync(int categoryId) =>
        _db.Products.AnyAsync(p => p.CategoryId == categoryId);

    public async Task<Category> AddAsync(Category category)
    {
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return category;
    }

    public async Task UpdateAsync(Category category)
    {
        _db.Categories.Update(category);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
    }
}
