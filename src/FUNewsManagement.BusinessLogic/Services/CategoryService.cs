using FUNewsManagement.BusinessLogic.Interfaces;
using FUNewsManagement.DataAccess.Repositories;
using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.BusinessLogic.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;
    public CategoryService(ICategoryRepository repo) => _repo = repo;

    public Task<List<Category>> SearchAsync(string? keyword = null, bool activeOnly = false)
        => _repo.GetAllAsync(keyword, activeOnly);

    public Task<Category?> GetByIdAsync(short id) => _repo.GetByIdAsync(id);

    public async Task<(bool Success, string? Error)> CreateAsync(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.CategoryName) || string.IsNullOrWhiteSpace(category.CategoryDescription))
            return (false, "Tên và mô tả danh mục bắt buộc.");

        category.CategoryName = category.CategoryName.Trim();
        if (await _repo.NameExistsAsync(category.CategoryName))
            return (false, "Tên danh mục đã tồn tại.");

        if (category.ParentCategoryID.HasValue)
        {
            var parent = await _repo.GetByIdAsync(category.ParentCategoryID.Value);
            if (parent is null) return (false, "Danh mục cha không tồn tại.");
        }

        await _repo.AddAsync(category);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(Category category)
    {
        var existing = await _repo.GetByIdAsync(category.CategoryID);
        if (existing is null) return (false, "Không tìm thấy danh mục.");

        if (string.IsNullOrWhiteSpace(category.CategoryName) || string.IsNullOrWhiteSpace(category.CategoryDescription))
            return (false, "Tên và mô tả danh mục bắt buộc.");

        category.CategoryName = category.CategoryName.Trim();
        if (await _repo.NameExistsAsync(category.CategoryName, category.CategoryID))
            return (false, "Tên danh mục đã tồn tại.");

        if (category.ParentCategoryID == category.CategoryID)
            return (false, "Danh mục không thể là cha của chính nó.");

        if (category.ParentCategoryID.HasValue)
        {
            var parent = await _repo.GetByIdAsync(category.ParentCategoryID.Value);
            if (parent is null) return (false, "Danh mục cha không tồn tại.");
        }

        existing.CategoryName = category.CategoryName;
        existing.CategoryDescription = category.CategoryDescription.Trim();
        existing.ParentCategoryID = category.ParentCategoryID;
        existing.IsActive = category.IsActive;

        await _repo.UpdateAsync(existing);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(short id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return (false, "Không tìm thấy danh mục.");

        if (await _repo.HasNewsAsync(id))
            return (false, "Không thể xóa: danh mục đang được dùng bởi bài viết.");

        if (await _repo.HasChildrenAsync(id))
            return (false, "Không thể xóa: danh mục còn danh mục con.");

        await _repo.DeleteAsync(existing);
        return (true, null);
    }
}
