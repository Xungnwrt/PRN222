using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.BusinessLogic.Interfaces;

public interface ITagService
{
    Task<List<Tag>> SearchAsync(string? keyword = null);
    Task<Tag?> GetByIdAsync(int id);
    Task<(bool Success, string? Error)> CreateAsync(Tag tag);
    Task<(bool Success, string? Error)> UpdateAsync(Tag tag);
    Task<(bool Success, string? Error)> DeleteAsync(int id);
}
