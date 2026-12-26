using CinemaApp.Data;
using CinemaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Repositories;

public class MovieRepository(CatalogDbContext db) : GenericRepository<Movie>(db), IMovieRepository
{
    public async Task<IReadOnlyList<Movie>> GetByGenreAsync(int genreId, CancellationToken ct = default)
        => await db.Movies.AsNoTracking().Include(m => m.Genre).Where(m => m.GenreId == genreId).ToListAsync(ct);
    public async Task<IReadOnlyList<Movie>> GetAvailableAsync(CancellationToken ct = default)
        => await db.Movies.AsNoTracking().Include(m => m.Genre).Where(m => m.IsAvailable).ToListAsync(ct);
}
