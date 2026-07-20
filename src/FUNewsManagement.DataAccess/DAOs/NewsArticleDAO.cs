using FUNewsManagement.DataAccess.Context;
using FUNewsManagement.Models.Entities;
using FUNewsManagement.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FUNewsManagement.DataAccess.DAOs;

public sealed class NewsArticleDAO
{
    private static readonly Lazy<NewsArticleDAO> _instance = new(() => new NewsArticleDAO());
    public static NewsArticleDAO Instance => _instance.Value;
    private NewsArticleDAO() { }

    private static IQueryable<NewsArticle> BaseQuery(FunewsDbContext context) =>
        context.NewsArticles
            .Include(n => n.Category)
            .Include(n => n.CreatedBy)
            .Include(n => n.NewsTags).ThenInclude(nt => nt.Tag)
            .Include(n => n.Approvals.OrderByDescending(a => a.ActionDate));

    public async Task<List<NewsArticle>> SearchAsync(
        FunewsDbContext context,
        string? keyword = null,
        short? categoryId = null,
        byte? workflowStatus = null,
        short? createdById = null,
        bool? publishedOnly = null,
        int page = 1,
        int pageSize = 10)
    {
        var query = BaseQuery(context).AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            query = query.Where(n =>
                (n.NewsTitle != null && n.NewsTitle.Contains(keyword)) ||
                n.Headline.Contains(keyword) ||
                (n.NewsContent != null && n.NewsContent.Contains(keyword)));
        }

        if (categoryId.HasValue)
            query = query.Where(n => n.CategoryID == categoryId);

        if (workflowStatus.HasValue)
            query = query.Where(n => n.WorkflowStatus == workflowStatus.Value);

        if (createdById.HasValue)
            query = query.Where(n => n.CreatedByID == createdById);

        if (publishedOnly == true)
            query = query.Where(n =>
                n.WorkflowStatus == (byte)WorkflowStatus.Published &&
                n.NewsStatus == true);

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        return await query
            .OrderByDescending(n => n.CreatedDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> CountAsync(
        FunewsDbContext context,
        string? keyword = null,
        short? categoryId = null,
        byte? workflowStatus = null,
        short? createdById = null,
        bool? publishedOnly = null)
    {
        var query = context.NewsArticles.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            query = query.Where(n =>
                (n.NewsTitle != null && n.NewsTitle.Contains(keyword)) ||
                n.Headline.Contains(keyword) ||
                (n.NewsContent != null && n.NewsContent.Contains(keyword)));
        }

        if (categoryId.HasValue)
            query = query.Where(n => n.CategoryID == categoryId);

        if (workflowStatus.HasValue)
            query = query.Where(n => n.WorkflowStatus == workflowStatus.Value);

        if (createdById.HasValue)
            query = query.Where(n => n.CreatedByID == createdById);

        if (publishedOnly == true)
            query = query.Where(n =>
                n.WorkflowStatus == (byte)WorkflowStatus.Published &&
                n.NewsStatus == true);

        return await query.CountAsync();
    }

    public Task<NewsArticle?> GetByIdAsync(FunewsDbContext context, string id, bool tracking = true)
    {
        var query = BaseQuery(context);
        if (!tracking)
            query = query.AsNoTracking();
        return query.FirstOrDefaultAsync(n => n.NewsArticleID == id);
    }

    public async Task AddAsync(FunewsDbContext context, NewsArticle article, IEnumerable<int> tagIds)
    {
        await context.NewsArticles.AddAsync(article);
        foreach (var tagId in tagIds.Distinct())
        {
            await context.NewsTags.AddAsync(new NewsTag
            {
                NewsArticleID = article.NewsArticleID,
                TagID = tagId
            });
        }
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(FunewsDbContext context, NewsArticle article, IEnumerable<int>? tagIds = null)
    {
        context.NewsArticles.Update(article);

        if (tagIds != null)
        {
            var existing = await context.NewsTags
                .Where(nt => nt.NewsArticleID == article.NewsArticleID)
                .ToListAsync();
            context.NewsTags.RemoveRange(existing);

            foreach (var tagId in tagIds.Distinct())
            {
                await context.NewsTags.AddAsync(new NewsTag
                {
                    NewsArticleID = article.NewsArticleID,
                    TagID = tagId
                });
            }
        }

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(FunewsDbContext context, NewsArticle article)
    {
        context.NewsArticles.Remove(article);
        await context.SaveChangesAsync();
    }

    public async Task AddApprovalAsync(FunewsDbContext context, ArticleApproval approval)
    {
        await context.ArticleApprovals.AddAsync(approval);
        await context.SaveChangesAsync();
    }

    public async Task<List<NewsArticle>> GetByCreatedDateRangeAsync(
        FunewsDbContext context,
        DateTime startDate,
        DateTime endDate)
    {
        var start = startDate.Date;
        var end = endDate.Date.AddDays(1);

        return await BaseQuery(context).AsNoTracking()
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

    public async Task<Dictionary<string, int>> CountByCategoryAsync(FunewsDbContext context)
    {
        return await context.NewsArticles
            .AsNoTracking()
            .Include(n => n.Category)
            .GroupBy(n => n.Category != null ? n.Category.CategoryName : "N/A")
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Name, x => x.Count);
    }

    public async Task<string> GenerateNextIdAsync(FunewsDbContext context)
    {
        var ids = await context.NewsArticles
            .AsNoTracking()
            .Select(n => n.NewsArticleID)
            .ToListAsync();

        var max = 0;
        foreach (var id in ids)
        {
            if (int.TryParse(id, out var num) && num > max)
                max = num;
        }

        return (max + 1).ToString();
    }
}
