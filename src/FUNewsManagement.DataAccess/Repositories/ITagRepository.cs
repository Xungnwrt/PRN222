using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.DataAccess.Repositories;

public interface ITagRepository
{
    Task<List<Tag>> GetAllAsync(string? keyword = null);
    Task<Tag?> GetByIdAsync(int id);
    Task AddAsync(Tag tag);
    Task UpdateAsync(Tag tag);
    Task DeleteAsync(Tag tag);
    Task<bool> IsUsedAsync(int tagId);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
}
