using FUNewsManagement.DataAccess.Context;
using FUNewsManagement.DataAccess.DAOs;
using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.DataAccess.Repositories;

public class SystemAccountRepository : ISystemAccountRepository
{
    private readonly FunewsDbContext _context;

    public SystemAccountRepository(FunewsDbContext context)
    {
        _context = context;
    }

    public Task<SystemAccount?> GetByEmailAsync(string email)
        => SystemAccountDAO.Instance.GetByEmailAsync(_context, email);

    public Task<SystemAccount?> GetByIdAsync(short id)
        => SystemAccountDAO.Instance.GetByIdAsync(_context, id);

    public Task<List<SystemAccount>> GetAllAsync(string? keyword = null)
        => SystemAccountDAO.Instance.GetAllAsync(_context, keyword);

    public Task AddAsync(SystemAccount account)
        => SystemAccountDAO.Instance.AddAsync(_context, account);

    public Task UpdateAsync(SystemAccount account)
        => SystemAccountDAO.Instance.UpdateAsync(_context, account);

    public Task DeleteAsync(SystemAccount account)
        => SystemAccountDAO.Instance.DeleteAsync(_context, account);

    public Task<bool> EmailExistsAsync(string email, short? excludeId = null)
        => SystemAccountDAO.Instance.EmailExistsAsync(_context, email, excludeId);

    public Task<bool> HasCreatedArticlesAsync(short accountId)
        => SystemAccountDAO.Instance.HasCreatedArticlesAsync(_context, accountId);
}
