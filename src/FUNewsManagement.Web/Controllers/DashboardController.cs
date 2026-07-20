using FUNewsManagement.BusinessLogic.Interfaces;
using FUNewsManagement.Models.Constants;
using FUNewsManagement.Models.Enums;
using FUNewsManagement.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FUNewsManagement.Web.Controllers;

[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Editor}")]
public class DashboardController : Controller
{
    private readonly INewsService _newsService;

    public DashboardController(INewsService newsService) => _newsService = newsService;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var workflow = await _newsService.GetWorkflowSummaryAsync();
        var categories = await _newsService.GetCategorySummaryAsync();

        return View(new DashboardViewModel
        {
            WorkflowSummary = workflow,
            CategorySummary = categories,
            TotalArticles = workflow.Values.Sum(),
            PublishedCount = workflow.GetValueOrDefault((byte)WorkflowStatus.Published),
            PendingCount = workflow.GetValueOrDefault((byte)WorkflowStatus.Pending)
        });
    }
}
