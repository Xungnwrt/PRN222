using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.DataAccess.Repositories;

public interface ISystemAccountRepository
{
    Task<SystemAccount?> GetByEmailAsync(string email);
    Task<SystemAccount?> GetByIdAsync(short id);
    Task<List<SystemAccount>> GetAllAsync(string? keyword = null);
    Task AddAsync(SystemAccount account);
    Task UpdateAsync(SystemAccount account);
    Task DeleteAsync(SystemAccount account);
    Task<bool> EmailExistsAsync(string email, short? excludeId = null);
    Task<bool> HasCreatedArticlesAsync(short accountId);
}
