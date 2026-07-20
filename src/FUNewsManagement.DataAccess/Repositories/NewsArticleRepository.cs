using FUNewsManagement.DataAccess.Context;
using FUNewsManagement.DataAccess.DAOs;
using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.DataAccess.Repositories;

public class NewsArticleRepository : INewsArticleRepository
{
    private readonly FunewsDbContext _context;
    public NewsArticleRepository(FunewsDbContext context) => _context = context;

    public Task<List<NewsArticle>> SearchAsync(
        string? keyword = null,
        short? categoryId = null,
        byte? workflowStatus = null,
        short? createdById = null,
        bool? publishedOnly = null,
        int page = 1,
        int pageSize = 10)
        => NewsArticleDAO.Instance.SearchAsync(
            _context, keyword, categoryId, workflowStatus, createdById, publishedOnly, page, pageSize);

    public Task<int> CountAsync(
        string? keyword = null,
        short? categoryId = null,
        byte? workflowStatus = null,
        short? createdById = null,
        bool? publishedOnly = null)
        => NewsArticleDAO.Instance.CountAsync(
            _context, keyword, categoryId, workflowStatus, createdById, publishedOnly);

    public Task<NewsArticle?> GetByIdAsync(string id, bool tracking = true)
        => NewsArticleDAO.Instance.GetByIdAsync(_context, id, tracking);

    public Task AddAsync(NewsArticle article, IEnumerable<int> tagIds)
        => NewsArticleDAO.Instance.AddAsync(_context, article, tagIds);

    public Task UpdateAsync(NewsArticle article, IEnumerable<int>? tagIds = null)
        => NewsArticleDAO.Instance.UpdateAsync(_context, article, tagIds);

    public Task DeleteAsync(NewsArticle article)
        => NewsArticleDAO.Instance.DeleteAsync(_context, article);

    public Task AddApprovalAsync(ArticleApproval approval)
        => NewsArticleDAO.Instance.AddApprovalAsync(_context, approval);

    public Task<List<NewsArticle>> GetByCreatedDateRangeAsync(DateTime startDate, DateTime endDate)
        => NewsArticleDAO.Instance.GetByCreatedDateRangeAsync(_context, startDate, endDate);

    public Task<Dictionary<byte, int>> CountByWorkflowAsync()
        => NewsArticleDAO.Instance.CountByWorkflowAsync(_context);

    public Task<Dictionary<string, int>> CountByCategoryAsync()
        => NewsArticleDAO.Instance.CountByCategoryAsync(_context);

    public Task<string> GenerateNextIdAsync()
        => NewsArticleDAO.Instance.GenerateNextIdAsync(_context);
}
