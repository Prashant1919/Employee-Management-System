using System.Linq.Expressions;
using EMS.Domain.Common;

namespace EMS.Infrastructure.Repositories;

// Generic interface - works for any entity (Employee, Department, etc.)
public interface IGenericRepository<T> where T : BaseEntity
{
    // Read
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

    // For building custom queries with Include, OrderBy, etc.
    IQueryable<T> Query();

    // Write
    Task AddAsync(T entity);
    Task AddRangeAsync(IEnumerable<T> entities);
    void Update(T entity);
    void Remove(T entity);

    // Soft delete - marks IsDeleted = true instead of deleting
    void SoftDelete(T entity);
}
