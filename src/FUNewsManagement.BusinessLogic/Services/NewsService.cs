using FUNewsManagement.BusinessLogic.Interfaces;
using FUNewsManagement.DataAccess.Repositories;
using FUNewsManagement.Models.Entities;
using FUNewsManagement.Models.Enums;

namespace FUNewsManagement.BusinessLogic.Services;

public class NewsService : INewsService
{
    private readonly INewsArticleRepository _newsRepo;

    public NewsService(INewsArticleRepository newsRepo)
    {
        _newsRepo = newsRepo;
    }

    public async Task<(List<NewsArticle> Items, int Total)> SearchAsync(
        string? keyword = null,
        short? categoryId = null,
        byte? workflowStatus = null,
        short? createdById = null,
        bool? publishedOnly = null,
        int page = 1,
        int pageSize = 10)
    {
        var items = await _newsRepo.SearchAsync(keyword, categoryId, workflowStatus, createdById, publishedOnly, page, pageSize);
        var total = await _newsRepo.CountAsync(keyword, categoryId, workflowStatus, createdById, publishedOnly);
        return (items, total);
    }

    public Task<NewsArticle?> GetByIdAsync(string id)
        => _newsRepo.GetByIdAsync(id, tracking: false);

    public async Task<(bool Success, string? Error, string? Id)> CreateDraftAsync(
        NewsArticle article, IEnumerable<int> tagIds, short staffId)
    {
        if (string.IsNullOrWhiteSpace(article.Headline))
            return (false, "Headline bắt buộc.", null);

        if (!article.CategoryID.HasValue)
            return (false, "Category bắt buộc.", null);

        article.NewsArticleID = await _newsRepo.GenerateNextIdAsync();
        article.CreatedByID = staffId;
        article.UpdatedByID = staffId;
        article.CreatedDate = DateTime.UtcNow;
        article.ModifiedDate = DateTime.UtcNow;
        article.WorkflowStatus = (byte)WorkflowStatus.Draft;
        article.NewsStatus = false;
        article.RejectionReason = null;

        await _newsRepo.AddAsync(article, tagIds);
        return (true, null, article.NewsArticleID);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(
        NewsArticle input, IEnumerable<int> tagIds, short actorId, bool isEditor)
    {
        var article = await _newsRepo.GetByIdAsync(input.NewsArticleID, tracking: true);
        if (article is null) return (false, "Không tìm thấy bài viết.");

        if (!isEditor && article.CreatedByID != actorId)
            return (false, "Bạn chỉ được sửa bài của mình.");

        var status = (WorkflowStatus)article.WorkflowStatus;
        if (!isEditor && status is not (WorkflowStatus.Draft or WorkflowStatus.Rejected))
            return (false, "Chỉ được sửa bài ở trạng thái Draft hoặc Rejected.");

        if (string.IsNullOrWhiteSpace(input.Headline))
            return (false, "Headline bắt buộc.");

        article.NewsTitle = input.NewsTitle;
        article.Headline = input.Headline.Trim();
        article.NewsContent = input.NewsContent;
        article.NewsSource = input.NewsSource;
        article.CategoryID = input.CategoryID;
        article.UpdatedByID = actorId;
        article.ModifiedDate = DateTime.UtcNow;

        if (status == WorkflowStatus.Rejected)
        {
            article.RejectionReason = null;
        }

        await _newsRepo.UpdateAsync(article, tagIds);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(string id, short actorId, bool isEditor)
    {
        var article = await _newsRepo.GetByIdAsync(id, tracking: true);
        if (article is null) return (false, "Không tìm thấy bài viết.");

        if (!isEditor && article.CreatedByID != actorId)
            return (false, "Bạn chỉ được xóa bài của mình.");

        var status = (WorkflowStatus)article.WorkflowStatus;
        if (!isEditor && status is not (WorkflowStatus.Draft or WorkflowStatus.Rejected))
            return (false, "Chỉ được xóa bài Draft/Rejected.");

        await _newsRepo.DeleteAsync(article);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> SubmitAsync(string id, short staffId)
    {
        var article = await _newsRepo.GetByIdAsync(id, tracking: true);
        if (article is null) return (false, "Không tìm thấy bài viết.");
        if (article.CreatedByID != staffId) return (false, "Bạn chỉ gửi duyệt bài của mình.");

        var from = (WorkflowStatus)article.WorkflowStatus;
        if (from is not (WorkflowStatus.Draft or WorkflowStatus.Rejected))
            return (false, "Chỉ gửi duyệt từ Draft hoặc Rejected.");

        article.WorkflowStatus = (byte)WorkflowStatus.Pending;
        article.RejectionReason = null;
        article.UpdatedByID = staffId;
        article.ModifiedDate = DateTime.UtcNow;
        await _newsRepo.UpdateAsync(article);
        await AddHistory(id, ApprovalActionType.Submit, staffId, "Submitted for review", from, WorkflowStatus.Pending);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> ApproveAsync(string id, short editorId, string? comments)
    {
        var article = await _newsRepo.GetByIdAsync(id, tracking: true);
        if (article is null) return (false, "Không tìm thấy bài viết.");

        var from = (WorkflowStatus)article.WorkflowStatus;
        if (from != WorkflowStatus.Pending)
            return (false, "Chỉ duyệt bài đang Pending.");

        article.WorkflowStatus = (byte)WorkflowStatus.Approved;
        article.RejectionReason = null;
        article.UpdatedByID = editorId;
        article.ModifiedDate = DateTime.UtcNow;
        await _newsRepo.UpdateAsync(article);
        await AddHistory(id, ApprovalActionType.Approve, editorId, comments ?? "Approved", from, WorkflowStatus.Approved);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> RejectAsync(string id, short editorId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            return (false, "Lý do từ chối bắt buộc.");

        var article = await _newsRepo.GetByIdAsync(id, tracking: true);
        if (article is null) return (false, "Không tìm thấy bài viết.");

        var from = (WorkflowStatus)article.WorkflowStatus;
        if (from != WorkflowStatus.Pending)
            return (false, "Chỉ từ chối bài đang Pending.");

        article.WorkflowStatus = (byte)WorkflowStatus.Rejected;
        article.RejectionReason = reason.Trim();
        article.UpdatedByID = editorId;
        article.ModifiedDate = DateTime.UtcNow;
        await _newsRepo.UpdateAsync(article);
        await AddHistory(id, ApprovalActionType.Reject, editorId, reason.Trim(), from, WorkflowStatus.Rejected);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> PublishAsync(string id, short editorId)
    {
        var article = await _newsRepo.GetByIdAsync(id, tracking: true);
        if (article is null) return (false, "Không tìm thấy bài viết.");

        var from = (WorkflowStatus)article.WorkflowStatus;
        if (from != WorkflowStatus.Approved)
            return (false, "Chỉ xuất bản bài đã Approved.");

        article.WorkflowStatus = (byte)WorkflowStatus.Published;
        article.NewsStatus = true;
        article.PublishedDate = DateTime.UtcNow;
        article.UpdatedByID = editorId;
        article.ModifiedDate = DateTime.UtcNow;
        await _newsRepo.UpdateAsync(article);
        await AddHistory(id, ApprovalActionType.Publish, editorId, "Published", from, WorkflowStatus.Published);
        return (true, null);
    }

    public Task<Dictionary<byte, int>> GetWorkflowSummaryAsync()
        => _newsRepo.CountByWorkflowAsync();

    public Task<Dictionary<string, int>> GetCategorySummaryAsync()
        => _newsRepo.CountByCategoryAsync();

    private Task AddHistory(
        string newsId,
        ApprovalActionType action,
        short byId,
        string? comments,
        WorkflowStatus? from,
        WorkflowStatus to)
        => _newsRepo.AddApprovalAsync(new ArticleApproval
        {
            NewsArticleID = newsId,
            ActionType = (byte)action,
            ActionByID = byId,
            ActionDate = DateTime.UtcNow,
            Comments = comments,
            FromStatus = from.HasValue ? (byte)from.Value : null,
            ToStatus = (byte)to
        });
}
