using CinemaApp.Data;
namespace CinemaApp.Services;
public sealed class CatalogUnitOfWork(CatalogDbContext db) : IAppUnitOfWork
{ public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct); }
