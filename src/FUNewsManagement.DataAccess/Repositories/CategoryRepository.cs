using FUNewsManagement.DataAccess.Context;
using FUNewsManagement.DataAccess.DAOs;
using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.DataAccess.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly FunewsDbContext _context;
    public CategoryRepository(FunewsDbContext context) => _context = context;

    public Task<List<Category>> GetAllAsync(string? keyword = null, bool activeOnly = false)
        => CategoryDAO.Instance.GetAllAsync(_context, keyword, activeOnly);

    public Task<Category?> GetByIdAsync(short id)
        => CategoryDAO.Instance.GetByIdAsync(_context, id);

    public Task AddAsync(Category category)
        => CategoryDAO.Instance.AddAsync(_context, category);

    public Task UpdateAsync(Category category)
        => CategoryDAO.Instance.UpdateAsync(_context, category);

    public Task DeleteAsync(Category category)
        => CategoryDAO.Instance.DeleteAsync(_context, category);

    public Task<bool> HasNewsAsync(short categoryId)
        => CategoryDAO.Instance.HasNewsAsync(_context, categoryId);

    public Task<bool> HasChildrenAsync(short categoryId)
        => CategoryDAO.Instance.HasChildrenAsync(_context, categoryId);

    public Task<bool> NameExistsAsync(string name, short? excludeId = null)
        => CategoryDAO.Instance.NameExistsAsync(_context, name, excludeId);
}
