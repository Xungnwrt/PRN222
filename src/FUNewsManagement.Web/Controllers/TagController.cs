using FUNewsManagement.BusinessLogic.Interfaces;
using FUNewsManagement.Models.Constants;
using FUNewsManagement.Models.Entities;
using FUNewsManagement.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FUNewsManagement.Web.Controllers;

[Authorize(Roles = $"{AppRoles.Editor},{AppRoles.Admin}")]
public class TagController : Controller
{
    private readonly ITagService _service;
    public TagController(ITagService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        ViewBag.Search = search;
        return View(await _service.SearchAsync(search));
    }

    [HttpGet]
    public IActionResult Create()
        => View("Form", new TagFormViewModel { IsEdit = false });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TagFormViewModel model)
    {
        model.IsEdit = false;
        if (!ModelState.IsValid) return View("Form", model);

        var (ok, error) = await _service.CreateAsync(new Tag
        {
            TagName = model.TagName,
            Note = model.Note
        });

        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Tạo thất bại.");
            return View("Form", model);
        }

        TempData["Success"] = "Tạo tag thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _service.GetByIdAsync(id);
        if (item is null) return NotFound();

        return View("Form", new TagFormViewModel
        {
            TagID = item.TagID,
            TagName = item.TagName,
            Note = item.Note,
            IsEdit = true
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TagFormViewModel model)
    {
        model.IsEdit = true;
        if (!ModelState.IsValid) return View("Form", model);

        var (ok, error) = await _service.UpdateAsync(new Tag
        {
            TagID = model.TagID,
            TagName = model.TagName,
            Note = model.Note
        });

        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Cập nhật thất bại.");
            return View("Form", model);
        }

        TempData["Success"] = "Cập nhật tag thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var (ok, error) = await _service.DeleteAsync(id);
        TempData[ok ? "Success" : "Error"] = ok ? "Đã xóa tag." : error;
        return RedirectToAction(nameof(Index));
    }
}
