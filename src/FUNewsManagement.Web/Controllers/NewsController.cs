using System.Security.Claims;
using FUNewsManagement.BusinessLogic.Interfaces;
using FUNewsManagement.Models.Constants;
using FUNewsManagement.Models.Entities;
using FUNewsManagement.Web.Hubs;
using FUNewsManagement.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;

namespace FUNewsManagement.Web.Controllers;

[Authorize(Roles = $"{AppRoles.Staff},{AppRoles.Editor}")]
public class NewsController : Controller
{
    private readonly INewsService _newsService;
    private readonly ICategoryService _categoryService;
    private readonly ITagService _tagService;
    private readonly IHubContext<NewsHub> _hub;

    public NewsController(
        INewsService newsService,
        ICategoryService categoryService,
        ITagService tagService,
        IHubContext<NewsHub> hub)
    {
        _newsService = newsService;
        _categoryService = categoryService;
        _tagService = tagService;
        _hub = hub;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? keyword, short? categoryId, byte? workflowStatus, int page = 1)
    {
        short? createdBy = null;
        if (User.IsInRole(AppRoles.Staff) && !User.IsInRole(AppRoles.Editor))
            createdBy = GetAccountId();

        var (items, total) = await _newsService.SearchAsync(keyword, categoryId, workflowStatus, createdBy, null, page, 10);
        var categories = await _categoryService.SearchAsync(activeOnly: true);

        return View(new NewsListViewModel
        {
            Keyword = keyword,
            CategoryId = categoryId,
            WorkflowStatus = workflowStatus,
            Page = page,
            Total = total,
            Items = items,
            Categories = new SelectList(categories, "CategoryID", "CategoryName", categoryId)
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(string id)
    {
        var article = await _newsService.GetByIdAsync(id);
        if (article is null) return NotFound();

        if (User.IsInRole(AppRoles.Staff) && !User.IsInRole(AppRoles.Editor)
            && article.CreatedByID != GetAccountId())
            return Forbid();

        return View(article);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View("Form", await BuildFormAsync(new NewsFormViewModel { IsEdit = false }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NewsFormViewModel model)
    {
        model.IsEdit = false;
        if (!ModelState.IsValid)
            return View("Form", await BuildFormAsync(model));

        var entity = MapEntity(model);
        var (ok, error, id) = await _newsService.CreateDraftAsync(entity, model.SelectedTagIds, GetAccountId());
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Tạo thất bại.");
            return View("Form", await BuildFormAsync(model));
        }

        await _hub.Clients.All.SendAsync("NewsChanged", new { action = "created", id });
        TempData["Success"] = "Đã tạo bài nháp.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var article = await _newsService.GetByIdAsync(id);
        if (article is null) return NotFound();

        var isEditor = User.IsInRole(AppRoles.Editor);
        if (!isEditor && article.CreatedByID != GetAccountId())
            return Forbid();

        var model = new NewsFormViewModel
        {
            NewsArticleID = article.NewsArticleID,
            NewsTitle = article.NewsTitle,
            Headline = article.Headline,
            NewsContent = article.NewsContent,
            NewsSource = article.NewsSource,
            CategoryID = article.CategoryID,
            SelectedTagIds = article.NewsTags.Select(t => t.TagID).ToList(),
            WorkflowStatus = article.WorkflowStatus,
            RejectionReason = article.RejectionReason,
            IsEdit = true
        };
        return View("Form", await BuildFormAsync(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(NewsFormViewModel model)
    {
        model.IsEdit = true;
        if (!ModelState.IsValid)
            return View("Form", await BuildFormAsync(model));

        var entity = MapEntity(model);
        entity.NewsArticleID = model.NewsArticleID!;
        var (ok, error) = await _newsService.UpdateAsync(entity, model.SelectedTagIds, GetAccountId(), User.IsInRole(AppRoles.Editor));
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Cập nhật thất bại.");
            return View("Form", await BuildFormAsync(model));
        }

        await _hub.Clients.All.SendAsync("NewsChanged", new { action = "updated", id = model.NewsArticleID });
        TempData["Success"] = "Đã cập nhật bài viết.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var (ok, error) = await _newsService.DeleteAsync(id, GetAccountId(), User.IsInRole(AppRoles.Editor));
        TempData[ok ? "Success" : "Error"] = ok ? "Đã xóa bài viết." : error;
        if (ok) await _hub.Clients.All.SendAsync("NewsChanged", new { action = "deleted", id });
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{AppRoles.Staff},{AppRoles.Editor}")]
    public async Task<IActionResult> Submit(string id)
    {
        var (ok, error) = await _newsService.SubmitAsync(id, GetAccountId());
        TempData[ok ? "Success" : "Error"] = ok ? "Đã gửi duyệt." : error;
        if (ok) await _hub.Clients.All.SendAsync("NewsChanged", new { action = "submitted", id });
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Editor)]
    public async Task<IActionResult> Approve(string id)
    {
        var (ok, error) = await _newsService.ApproveAsync(id, GetAccountId(), "Approved");
        TempData[ok ? "Success" : "Error"] = ok ? "Đã duyệt bài." : error;
        if (ok) await _hub.Clients.All.SendAsync("NewsChanged", new { action = "approved", id });
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = AppRoles.Editor)]
    public async Task<IActionResult> Reject(string id)
    {
        var article = await _newsService.GetByIdAsync(id);
        if (article is null) return NotFound();
        return View(new RejectViewModel { NewsArticleID = id, Headline = article.Headline });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Editor)]
    public async Task<IActionResult> Reject(RejectViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var (ok, error) = await _newsService.RejectAsync(model.NewsArticleID, GetAccountId(), model.Reason);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Từ chối thất bại.");
            return View(model);
        }

        await _hub.Clients.All.SendAsync("NewsChanged", new { action = "rejected", id = model.NewsArticleID });
        TempData["Success"] = "Đã từ chối bài viết.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Editor)]
    public async Task<IActionResult> Publish(string id)
    {
        var (ok, error) = await _newsService.PublishAsync(id, GetAccountId());
        TempData[ok ? "Success" : "Error"] = ok ? "Đã xuất bản." : error;
        if (ok) await _hub.Clients.All.SendAsync("NewsChanged", new { action = "published", id });
        return RedirectToAction(nameof(Index));
    }

    private async Task<NewsFormViewModel> BuildFormAsync(NewsFormViewModel model)
    {
        var categories = await _categoryService.SearchAsync(activeOnly: true);
        var tags = await _tagService.SearchAsync();
        model.Categories = new SelectList(categories, "CategoryID", "CategoryName", model.CategoryID);
        model.Tags = new MultiSelectList(tags, "TagID", "TagName", model.SelectedTagIds);
        return model;
    }

    private static NewsArticle MapEntity(NewsFormViewModel model) => new()
    {
        NewsTitle = model.NewsTitle,
        Headline = model.Headline,
        NewsContent = model.NewsContent,
        NewsSource = model.NewsSource,
        CategoryID = model.CategoryID
    };

    private short GetAccountId()
    {
        var value = User.FindFirstValue("AccountId");
        return short.TryParse(value, out var id) ? id : (short)0;
    }
}
