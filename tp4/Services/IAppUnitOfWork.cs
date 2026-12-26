namespace CinemaApp.Services;
public interface IAppUnitOfWork { Task<int> SaveChangesAsync(CancellationToken ct = default); }
