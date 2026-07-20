using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.DataAccess.Repositories;

public interface INewsArticleRepository
{
    Task<List<NewsArticle>> SearchAsync(
        string? keyword = null,
        short? categoryId = null,
        byte? workflowStatus = null,
        short? createdById = null,
        bool? publishedOnly = null,
        int page = 1,
        int pageSize = 10);

    Task<int> CountAsync(
        string? keyword = null,
        short? categoryId = null,
        byte? workflowStatus = null,
        short? createdById = null,
        bool? publishedOnly = null);

    Task<NewsArticle?> GetByIdAsync(string id, bool tracking = true);
    Task AddAsync(NewsArticle article, IEnumerable<int> tagIds);
    Task UpdateAsync(NewsArticle article, IEnumerable<int>? tagIds = null);
    Task DeleteAsync(NewsArticle article);
    Task AddApprovalAsync(ArticleApproval approval);
    Task<List<NewsArticle>> GetByCreatedDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<Dictionary<byte, int>> CountByWorkflowAsync();
    Task<Dictionary<string, int>> CountByCategoryAsync();
    Task<string> GenerateNextIdAsync();
}
