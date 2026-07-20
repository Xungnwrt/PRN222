using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.BusinessLogic.Interfaces;

public interface ICategoryService
{
    Task<List<Category>> SearchAsync(string? keyword = null, bool activeOnly = false);
    Task<Category?> GetByIdAsync(short id);
    Task<(bool Success, string? Error)> CreateAsync(Category category);
    Task<(bool Success, string? Error)> UpdateAsync(Category category);
    Task<(bool Success, string? Error)> DeleteAsync(short id);
}
