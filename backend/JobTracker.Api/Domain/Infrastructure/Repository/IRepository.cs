using System.Linq.Expressions;

namespace JobTracker.Api.Infrastructure.Repository;

public interface IRepository<T> where T : class
{
    Task<List<T>> ListAsync(Expression<Func<T, bool>>? predicate = null);
    Task<T?> GetByIdAsync(int id);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}
