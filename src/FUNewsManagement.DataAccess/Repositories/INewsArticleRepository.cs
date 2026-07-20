using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.DataAccess.Repositories;

public interface INewsArticleRepository
{
    Task<List<NewsArticle>> GetByCreatedDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<Dictionary<byte, int>> CountByWorkflowAsync();
}
