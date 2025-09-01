using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace JobTracker.Api.Infrastructure.Repository;

public class EfRepository<T>(AppDbContext db) : IRepository<T> where T : class
{
    private readonly AppDbContext _db = db;

    public async Task<List<T>> ListAsync(Expression<Func<T, bool>>? predicate = null)
        => predicate is null
            ? await _db.Set<T>().ToListAsync()
            : await _db.Set<T>().Where(predicate).ToListAsync();

    public Task<T?> GetByIdAsync(int id) => _db.Set<T>().FindAsync(id).AsTask();

    public async Task<T> AddAsync(T entity)
    {
        _db.Set<T>().Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _db.Set<T>().Update(entity);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _db.Set<T>().Remove(entity);
        await _db.SaveChangesAsync();
    }
}
