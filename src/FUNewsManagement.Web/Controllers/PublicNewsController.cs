using FUNewsManagement.BusinessLogic.Interfaces;
using FUNewsManagement.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FUNewsManagement.Web.Controllers;

[AllowAnonymous]
public class PublicNewsController : Controller
{
    private readonly INewsService _newsService;
    private readonly ICategoryService _categoryService;

    public PublicNewsController(INewsService newsService, ICategoryService categoryService)
    {
        _newsService = newsService;
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? keyword, short? categoryId, int page = 1)
    {
        var (items, total) = await _newsService.SearchAsync(
            keyword, categoryId, null, null, publishedOnly: true, page, pageSize: 6);

        var categories = await _categoryService.SearchAsync(activeOnly: true);
        return View(new NewsListViewModel
        {
            Keyword = keyword,
            CategoryId = categoryId,
            Page = page,
            PageSize = 6,
            Total = total,
            Items = items,
            Categories = new SelectList(categories, "CategoryID", "CategoryName", categoryId)
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(string id)
    {
        var article = await _newsService.GetByIdAsync(id);
        if (article is null || article.WorkflowStatus != 4 || article.NewsStatus != true)
            return NotFound();

        return View(article);
    }
}
