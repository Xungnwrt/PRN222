using FUNewsManagement.DataAccess.Context;
using FUNewsManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FUNewsManagement.DataAccess.DAOs;

public sealed class NewsArticleDAO
{
    private static readonly Lazy<NewsArticleDAO> _instance = new(() => new NewsArticleDAO());
    public static NewsArticleDAO Instance => _instance.Value;

    private NewsArticleDAO()
    {
    }

    public async Task<List<NewsArticle>> GetByCreatedDateRangeAsync(
        FunewsDbContext context,
        DateTime startDate,
        DateTime endDate)
    {
        // Inclusive date range by calendar day
        var start = startDate.Date;
        var end = endDate.Date.AddDays(1);

        return await context.NewsArticles
            .AsNoTracking()
            .Include(n => n.Category)
            .Include(n => n.CreatedBy)
            .Where(n => n.CreatedDate >= start && n.CreatedDate < end)
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync();
    }

    public async Task<Dictionary<byte, int>> CountByWorkflowAsync(FunewsDbContext context)
    {
        return await context.NewsArticles
            .AsNoTracking()
            .GroupBy(n => n.WorkflowStatus)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count);
    }
}
