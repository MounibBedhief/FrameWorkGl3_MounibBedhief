using CinemaApp.ViewModels;
using CinemaApp.Models;

namespace CinemaApp.Services;

public interface IMovieService
{
    Task<IReadOnlyList<Movie>> GetByGenreAsync(int genreId, CancellationToken ct = default);
    Task<IReadOnlyList<Movie>> GetSortedAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Movie>> GetAvailableByGenreAsync(int genreId, int page, int pageSize, CancellationToken ct = default);
    Task<IReadOnlyList<MovieListItemVm>> GetMovieListAsync(CancellationToken ct = default);
    Task<IReadOnlyList<GenreMovieCountVm>> GetMovieCountByGenreAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable, CancellationToken ct = default);
    Task<bool> CanDeleteGenreAsync(int genreId, CancellationToken ct = default);
    Task<IReadOnlyList<MostRentedMovieVm>> GetMostRentedMoviesAsync(int top, CancellationToken ct = default);
    Task<IReadOnlyList<Movie>> GetNeverRentedMoviesAsync(CancellationToken ct = default);
    Task<double> GetAverageRentalsPerCustomerAsync(CancellationToken ct = default);
    Task<Movie?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Genre>> GetGenresAsync(CancellationToken ct = default);
    Task SaveMovieAsync(Movie movie, CancellationToken ct = default);
    Task<bool> UpdateMovieAsync(Movie movie, CancellationToken ct = default);
    Task<bool> DeleteMovieAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Genre>> GetAllGenresAsync(CancellationToken ct = default);
    Task AddGenreAsync(Genre genre, CancellationToken ct = default);
    string GetPaginationSql(int page, int pageSize, int? genreId = null);
    Task<IReadOnlyList<Movie>> GetMoviePageAsync(int? genreId, int page, int pageSize, CancellationToken ct = default);
    Task<(IReadOnlyList<Movie> Movies, string Sql)> GetMoviePageWithEarlyToListAsync(int page, int pageSize, CancellationToken ct = default);
    Task<bool> UpdateGenreAsync(Genre genre, CancellationToken ct = default);
    Task<bool> DeleteGenreAsync(int id, CancellationToken ct = default);
}
