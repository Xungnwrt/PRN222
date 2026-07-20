using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.DataAccess.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync(string? keyword = null, bool activeOnly = false);
    Task<Category?> GetByIdAsync(short id);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(Category category);
    Task<bool> HasNewsAsync(short categoryId);
    Task<bool> HasChildrenAsync(short categoryId);
    Task<bool> NameExistsAsync(string name, short? excludeId = null);
}
