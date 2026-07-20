using FUNewsManagement.BusinessLogic.Interfaces;
using FUNewsManagement.Models.Constants;
using FUNewsManagement.Models.Entities;
using FUNewsManagement.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FUNewsManagement.Web.Controllers;

[Authorize(Roles = $"{AppRoles.Editor},{AppRoles.Admin}")]
public class CategoryController : Controller
{
    private readonly ICategoryService _service;

    public CategoryController(ICategoryService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        ViewBag.Search = search;
        return View(await _service.SearchAsync(search));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
        => View("Form", await BuildForm(new CategoryFormViewModel { IsEdit = false, IsActive = true }));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        model.IsEdit = false;
        if (!ModelState.IsValid)
            return View("Form", await BuildForm(model));

        var (ok, error) = await _service.CreateAsync(new Category
        {
            CategoryName = model.CategoryName,
            CategoryDescription = model.CategoryDescription,
            ParentCategoryID = model.ParentCategoryID,
            IsActive = model.IsActive
        });

        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Tạo thất bại.");
            return View("Form", await BuildForm(model));
        }

        TempData["Success"] = "Tạo category thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(short id)
    {
        var item = await _service.GetByIdAsync(id);
        if (item is null) return NotFound();

        return View("Form", await BuildForm(new CategoryFormViewModel
        {
            CategoryID = item.CategoryID,
            CategoryName = item.CategoryName,
            CategoryDescription = item.CategoryDescription,
            ParentCategoryID = item.ParentCategoryID,
            IsActive = item.IsActive,
            IsEdit = true
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryFormViewModel model)
    {
        model.IsEdit = true;
        if (!ModelState.IsValid)
            return View("Form", await BuildForm(model));

        var (ok, error) = await _service.UpdateAsync(new Category
        {
            CategoryID = model.CategoryID,
            CategoryName = model.CategoryName,
            CategoryDescription = model.CategoryDescription,
            ParentCategoryID = model.ParentCategoryID,
            IsActive = model.IsActive
        });

        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Cập nhật thất bại.");
            return View("Form", await BuildForm(model));
        }

        TempData["Success"] = "Cập nhật category thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(short id)
    {
        var (ok, error) = await _service.DeleteAsync(id);
        TempData[ok ? "Success" : "Error"] = ok ? "Đã xóa category." : error;
        return RedirectToAction(nameof(Index));
    }

    private async Task<CategoryFormViewModel> BuildForm(CategoryFormViewModel model)
    {
        var parents = await _service.SearchAsync(activeOnly: true);
        if (model.IsEdit)
            parents = parents.Where(p => p.CategoryID != model.CategoryID).ToList();

        model.Parents = new SelectList(parents, "CategoryID", "CategoryName", model.ParentCategoryID);
        return model;
    }
}
