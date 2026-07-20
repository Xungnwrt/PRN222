using FUNewsManagement.DataAccess.Context;
using FUNewsManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FUNewsManagement.DataAccess.DAOs;

public sealed class CategoryDAO
{
    private static readonly Lazy<CategoryDAO> _instance = new(() => new CategoryDAO());
    public static CategoryDAO Instance => _instance.Value;
    private CategoryDAO() { }

    public async Task<List<Category>> GetAllAsync(FunewsDbContext context, string? keyword = null, bool activeOnly = false)
    {
        var query = context.Categories.AsNoTracking()
            .Include(c => c.ParentCategory)
            .AsQueryable();

        if (activeOnly)
            query = query.Where(c => c.IsActive);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            query = query.Where(c =>
                c.CategoryName.Contains(keyword) ||
                c.CategoryDescription.Contains(keyword));
        }

        return await query.OrderBy(c => c.CategoryName).ToListAsync();
    }

    public Task<Category?> GetByIdAsync(FunewsDbContext context, short id)
        => context.Categories.FirstOrDefaultAsync(c => c.CategoryID == id);

    public async Task AddAsync(FunewsDbContext context, Category category)
    {
        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(FunewsDbContext context, Category category)
    {
        context.Categories.Update(category);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(FunewsDbContext context, Category category)
    {
        context.Categories.Remove(category);
        await context.SaveChangesAsync();
    }

    public Task<bool> HasNewsAsync(FunewsDbContext context, short categoryId)
        => context.NewsArticles.AnyAsync(n => n.CategoryID == categoryId);

    public Task<bool> HasChildrenAsync(FunewsDbContext context, short categoryId)
        => context.Categories.AnyAsync(c => c.ParentCategoryID == categoryId);

    public Task<bool> NameExistsAsync(FunewsDbContext context, string name, short? excludeId = null)
        => context.Categories.AnyAsync(c =>
            c.CategoryName == name &&
            (!excludeId.HasValue || c.CategoryID != excludeId.Value));
}
