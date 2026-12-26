using CinemaApp.Models;

namespace CinemaApp.Repositories;

public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<IReadOnlyList<Movie>> GetByGenreAsync(int genreId, CancellationToken ct = default);
    Task<IReadOnlyList<Movie>> GetAvailableAsync(CancellationToken ct = default);
}
