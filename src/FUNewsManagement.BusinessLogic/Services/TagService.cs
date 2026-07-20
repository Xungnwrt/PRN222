using FUNewsManagement.BusinessLogic.Interfaces;
using FUNewsManagement.DataAccess.Repositories;
using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.BusinessLogic.Services;

public class TagService : ITagService
{
    private readonly ITagRepository _repo;
    public TagService(ITagRepository repo) => _repo = repo;

    public Task<List<Tag>> SearchAsync(string? keyword = null) => _repo.GetAllAsync(keyword);
    public Task<Tag?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

    public async Task<(bool Success, string? Error)> CreateAsync(Tag tag)
    {
        if (string.IsNullOrWhiteSpace(tag.TagName))
            return (false, "Tên tag bắt buộc.");

        tag.TagName = tag.TagName.Trim();
        if (await _repo.NameExistsAsync(tag.TagName))
            return (false, "Tag đã tồn tại.");

        await _repo.AddAsync(tag);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(Tag tag)
    {
        var existing = await _repo.GetByIdAsync(tag.TagID);
        if (existing is null) return (false, "Không tìm thấy tag.");

        if (string.IsNullOrWhiteSpace(tag.TagName))
            return (false, "Tên tag bắt buộc.");

        tag.TagName = tag.TagName.Trim();
        if (await _repo.NameExistsAsync(tag.TagName, tag.TagID))
            return (false, "Tag đã tồn tại.");

        existing.TagName = tag.TagName;
        existing.Note = tag.Note;
        await _repo.UpdateAsync(existing);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return (false, "Không tìm thấy tag.");

        if (await _repo.IsUsedAsync(id))
            return (false, "Không thể xóa: tag đang được gắn với bài viết.");

        await _repo.DeleteAsync(existing);
        return (true, null);
    }
}
