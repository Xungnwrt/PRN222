using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.BusinessLogic.Interfaces;

public interface IReportService
{
    Task<List<NewsArticle>> GetNewsByPeriodAsync(DateTime startDate, DateTime endDate);
    Task<Dictionary<byte, int>> GetWorkflowSummaryAsync();
}
