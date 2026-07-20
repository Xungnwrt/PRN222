using FUNewsManagement.DataAccess.Context;
using FUNewsManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FUNewsManagement.DataAccess.DAOs;

public sealed class TagDAO
{
    private static readonly Lazy<TagDAO> _instance = new(() => new TagDAO());
    public static TagDAO Instance => _instance.Value;
    private TagDAO() { }

    public async Task<List<Tag>> GetAllAsync(FunewsDbContext context, string? keyword = null)
    {
        var query = context.Tags.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            query = query.Where(t => t.TagName.Contains(keyword) || (t.Note != null && t.Note.Contains(keyword)));
        }
        return await query.OrderBy(t => t.TagName).ToListAsync();
    }

    public Task<Tag?> GetByIdAsync(FunewsDbContext context, int id)
        => context.Tags.FirstOrDefaultAsync(t => t.TagID == id);

    public async Task AddAsync(FunewsDbContext context, Tag tag)
    {
        await context.Tags.AddAsync(tag);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(FunewsDbContext context, Tag tag)
    {
        context.Tags.Update(tag);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(FunewsDbContext context, Tag tag)
    {
        context.Tags.Remove(tag);
        await context.SaveChangesAsync();
    }

    public Task<bool> IsUsedAsync(FunewsDbContext context, int tagId)
        => context.NewsTags.AnyAsync(nt => nt.TagID == tagId);

    public Task<bool> NameExistsAsync(FunewsDbContext context, string name, int? excludeId = null)
        => context.Tags.AnyAsync(t =>
            t.TagName == name &&
            (!excludeId.HasValue || t.TagID != excludeId.Value));
}
