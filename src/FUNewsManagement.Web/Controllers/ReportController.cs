using FUNewsManagement.BusinessLogic.Interfaces;
using FUNewsManagement.Models.Constants;
using FUNewsManagement.Models.Enums;
using FUNewsManagement.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FUNewsManagement.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class ReportController : Controller
{
    private readonly IReportService _reportService;

    public ReportController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = new ReportViewModel
        {
            WorkflowSummary = await _reportService.GetWorkflowSummaryAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ReportViewModel model)
    {
        model.WorkflowSummary = await _reportService.GetWorkflowSummaryAsync();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            model.Articles = await _reportService.GetNewsByPeriodAsync(model.StartDate, model.EndDate);
            model.HasSearched = true;
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        return View(model);
    }

    public static string WorkflowLabel(byte status) => ((WorkflowStatus)status).ToString();
}
