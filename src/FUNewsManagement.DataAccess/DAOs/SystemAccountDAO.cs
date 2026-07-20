using FUNewsManagement.DataAccess.Context;
using FUNewsManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FUNewsManagement.DataAccess.DAOs;

/// <summary>
/// Singleton DAO cho SystemAccount (theo yêu cầu PRN222).
/// </summary>
public sealed class SystemAccountDAO
{
    private static readonly Lazy<SystemAccountDAO> _instance = new(() => new SystemAccountDAO());
    public static SystemAccountDAO Instance => _instance.Value;

    private SystemAccountDAO()
    {
    }

    public async Task<SystemAccount?> GetByEmailAsync(FunewsDbContext context, string email)
    {
        return await context.SystemAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AccountEmail == email);
    }

    public async Task<SystemAccount?> GetByIdAsync(FunewsDbContext context, short id)
    {
        return await context.SystemAccounts.FindAsync(id);
    }

    public async Task<List<SystemAccount>> GetAllAsync(FunewsDbContext context, string? keyword = null)
    {
        var query = context.SystemAccounts.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            query = query.Where(a =>
                a.AccountName.Contains(keyword) ||
                a.AccountEmail.Contains(keyword));
        }

        return await query.OrderBy(a => a.AccountID).ToListAsync();
    }

    public async Task AddAsync(FunewsDbContext context, SystemAccount account)
    {
        await context.SystemAccounts.AddAsync(account);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(FunewsDbContext context, SystemAccount account)
    {
        context.SystemAccounts.Update(account);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(FunewsDbContext context, SystemAccount account)
    {
        context.SystemAccounts.Remove(account);
        await context.SaveChangesAsync();
    }

    public async Task<bool> EmailExistsAsync(FunewsDbContext context, string email, short? excludeId = null)
    {
        return await context.SystemAccounts.AnyAsync(a =>
            a.AccountEmail == email &&
            (!excludeId.HasValue || a.AccountID != excludeId.Value));
    }

    public async Task<bool> HasCreatedArticlesAsync(FunewsDbContext context, short accountId)
    {
        return await context.NewsArticles.AnyAsync(n => n.CreatedByID == accountId);
    }
}
