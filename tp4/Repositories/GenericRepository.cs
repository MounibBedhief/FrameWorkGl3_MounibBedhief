using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Repositories;

public class GenericRepository<T>(DbContext context) : IGenericRepository<T> where T : class
{
    private readonly DbSet<T> _set = context.Set<T>();
    public IQueryable<T> Query() => _set;
    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default) => await _set.AsNoTracking().ToListAsync(ct);
    public Task<T?> GetByIdAsync(object id, CancellationToken ct = default) => _set.FindAsync([id], ct).AsTask();
    public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        => await _set.AsNoTracking().Where(predicate).ToListAsync(ct);
    public async Task AddAsync(T entity, CancellationToken ct = default) => await _set.AddAsync(entity, ct);
    public void Update(T entity) => _set.Update(entity);
    public void Remove(T entity) => _set.Remove(entity);
}
