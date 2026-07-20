using FUNewsManagement.DataAccess.Context;
using FUNewsManagement.DataAccess.DAOs;
using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.DataAccess.Repositories;

public class NewsArticleRepository : INewsArticleRepository
{
    private readonly FunewsDbContext _context;

    public NewsArticleRepository(FunewsDbContext context)
    {
        _context = context;
    }

    public Task<List<NewsArticle>> GetByCreatedDateRangeAsync(DateTime startDate, DateTime endDate)
        => NewsArticleDAO.Instance.GetByCreatedDateRangeAsync(_context, startDate, endDate);

    public Task<Dictionary<byte, int>> CountByWorkflowAsync()
        => NewsArticleDAO.Instance.CountByWorkflowAsync(_context);
}
