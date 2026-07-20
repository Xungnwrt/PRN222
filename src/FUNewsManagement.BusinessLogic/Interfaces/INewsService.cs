using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.BusinessLogic.Interfaces;

public interface INewsService
{
    Task<(List<NewsArticle> Items, int Total)> SearchAsync(
        string? keyword = null,
        short? categoryId = null,
        byte? workflowStatus = null,
        short? createdById = null,
        bool? publishedOnly = null,
        int page = 1,
        int pageSize = 10);

    Task<NewsArticle?> GetByIdAsync(string id);
    Task<(bool Success, string? Error, string? Id)> CreateDraftAsync(NewsArticle article, IEnumerable<int> tagIds, short staffId);
    Task<(bool Success, string? Error)> UpdateAsync(NewsArticle article, IEnumerable<int> tagIds, short actorId, bool isEditor);
    Task<(bool Success, string? Error)> DeleteAsync(string id, short actorId, bool isEditor);
    Task<(bool Success, string? Error)> SubmitAsync(string id, short staffId);
    Task<(bool Success, string? Error)> ApproveAsync(string id, short editorId, string? comments);
    Task<(bool Success, string? Error)> RejectAsync(string id, short editorId, string reason);
    Task<(bool Success, string? Error)> PublishAsync(string id, short editorId);
    Task<Dictionary<byte, int>> GetWorkflowSummaryAsync();
    Task<Dictionary<string, int>> GetCategorySummaryAsync();
}
