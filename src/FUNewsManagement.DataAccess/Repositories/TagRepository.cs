using FUNewsManagement.DataAccess.Context;
using FUNewsManagement.DataAccess.DAOs;
using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.DataAccess.Repositories;

public class TagRepository : ITagRepository
{
    private readonly FunewsDbContext _context;
    public TagRepository(FunewsDbContext context) => _context = context;

    public Task<List<Tag>> GetAllAsync(string? keyword = null)
        => TagDAO.Instance.GetAllAsync(_context, keyword);

    public Task<Tag?> GetByIdAsync(int id)
        => TagDAO.Instance.GetByIdAsync(_context, id);

    public Task AddAsync(Tag tag)
        => TagDAO.Instance.AddAsync(_context, tag);

    public Task UpdateAsync(Tag tag)
        => TagDAO.Instance.UpdateAsync(_context, tag);

    public Task DeleteAsync(Tag tag)
        => TagDAO.Instance.DeleteAsync(_context, tag);

    public Task<bool> IsUsedAsync(int tagId)
        => TagDAO.Instance.IsUsedAsync(_context, tagId);

    public Task<bool> NameExistsAsync(string name, int? excludeId = null)
        => TagDAO.Instance.NameExistsAsync(_context, name, excludeId);
}
