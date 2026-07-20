namespace FUNewsManagement.DataAccess.Repositories;

/// <summary>
/// Interface Repository mẫu — các thành viên triển khai theo module của mình.
/// </summary>
public interface IGenericRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(object id);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task<int> SaveChangesAsync();
}
