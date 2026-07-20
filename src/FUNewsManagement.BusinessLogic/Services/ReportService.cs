using FUNewsManagement.BusinessLogic.Interfaces;
using FUNewsManagement.DataAccess.Repositories;
using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.BusinessLogic.Services;

public class ReportService : IReportService
{
    private readonly INewsArticleRepository _newsRepository;

    public ReportService(INewsArticleRepository newsRepository)
    {
        _newsRepository = newsRepository;
    }

    public async Task<List<NewsArticle>> GetNewsByPeriodAsync(DateTime startDate, DateTime endDate)
    {
        if (endDate.Date < startDate.Date)
        {
            throw new ArgumentException("EndDate phải lớn hơn hoặc bằng StartDate.");
        }

        return await _newsRepository.GetByCreatedDateRangeAsync(startDate, endDate);
    }

    public Task<Dictionary<byte, int>> GetWorkflowSummaryAsync()
        => _newsRepository.CountByWorkflowAsync();
}
