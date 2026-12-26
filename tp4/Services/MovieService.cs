using CinemaApp.Data;
using CinemaApp.Models;
using CinemaApp.Repositories;
using CinemaApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Services;

public class MovieService(IMovieRepository movies, IRentalRepository rentals, IGenericRepository<Genre> genres, IAppUnitOfWork unitOfWork) : IMovieService
{
    public string GetPaginationSql(int page, int pageSize, int? genreId = null)
    {
        IQueryable<Movie> q = movies.Query().AsNoTracking().Include(m => m.Genre);
        if (genreId.HasValue) q = q.Where(m => m.GenreId == genreId.Value);
        return q.OrderBy(m => m.Name).ThenBy(m => m.Genre!.Name).Skip((Math.Max(1,page)-1)*Math.Clamp(pageSize,1,100)).Take(Math.Clamp(pageSize,1,100)).ToQueryString();
    }
    public async Task<IReadOnlyList<Movie>> GetMoviePageAsync(int? genreId, int page, int pageSize, CancellationToken ct = default)
    {
        IQueryable<Movie> q = MovieQuery().AsNoTracking().Include(m => m.Genre);
        if (genreId.HasValue) q = q.Where(m => m.GenreId == genreId.Value);
        return await q.OrderBy(m => m.Name).ThenBy(m => m.Genre!.Name)
            .Skip((Math.Max(1,page)-1)*Math.Clamp(pageSize,1,100)).Take(Math.Clamp(pageSize,1,100)).ToListAsync(ct);
    }
    public async Task<(IReadOnlyList<Movie> Movies, string Sql)> GetMoviePageWithEarlyToListAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var q = MovieQuery().AsNoTracking().Include(m => m.Genre).OrderBy(m => m.Name);
        var sql = q.ToQueryString(); // Captured before the early materialization: no LIMIT/OFFSET.
        var rows = await q.ToListAsync(ct);
        var skip = (Math.Max(1,page)-1)*Math.Clamp(pageSize,1,100);
        return (rows.Skip(skip).Take(Math.Clamp(pageSize,1,100)).ToList(), sql);
    }
    public Task<Movie?> GetByIdAsync(int id, CancellationToken ct = default) => movies.Query().Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id, ct);
    public async Task<IReadOnlyList<Genre>> GetGenresAsync(CancellationToken ct = default) => await genres.Query().AsNoTracking().OrderBy(g => g.Name).ToListAsync(ct);
    public async Task SaveMovieAsync(Movie movie, CancellationToken ct = default) { if (movie.Id == 0) await movies.AddAsync(movie, ct); await unitOfWork.SaveChangesAsync(ct); }
    public async Task<bool> UpdateMovieAsync(Movie movie, CancellationToken ct = default) { var current = await movies.GetByIdAsync(movie.Id, ct); if (current is null) return false; current.Name = movie.Name; current.GenreId = movie.GenreId; movies.Update(current); await unitOfWork.SaveChangesAsync(ct); return true; }
    public async Task<bool> DeleteMovieAsync(int id, CancellationToken ct = default) { var movie=await movies.GetByIdAsync(id,ct); if(movie is null)return false; movies.Remove(movie); await unitOfWork.SaveChangesAsync(ct); return true; }
    public async Task<IReadOnlyList<Genre>> GetAllGenresAsync(CancellationToken ct = default) => await genres.Query().AsNoTracking().OrderBy(g=>g.Name).ToListAsync(ct);
    public async Task AddGenreAsync(Genre genre, CancellationToken ct = default) { await genres.AddAsync(genre, ct); await unitOfWork.SaveChangesAsync(ct); }
    public async Task<bool> UpdateGenreAsync(Genre genre, CancellationToken ct = default)
    { var current=await genres.GetByIdAsync(genre.Id,ct); if(current is null)return false; current.Name=genre.Name; genres.Update(current); await unitOfWork.SaveChangesAsync(ct); return true; }
    public async Task<bool> DeleteGenreAsync(int id, CancellationToken ct = default)
    { var current=await genres.GetByIdAsync(id,ct); if(current is null)return false; if(!await CanDeleteGenreAsync(id,ct))return false; genres.Remove(current); await unitOfWork.SaveChangesAsync(ct); return true; }
    private IQueryable<Movie> MovieQuery() => movies.Query();
    public Task<IReadOnlyList<Movie>> GetByGenreAsync(int id, CancellationToken ct = default) => movies.GetByGenreAsync(id, ct);
    public async Task<IReadOnlyList<Movie>> GetSortedAsync(CancellationToken ct = default)
        => await MovieQuery().AsNoTracking().Include(m => m.Genre).OrderBy(m => m.Name).ThenBy(m => m.Genre!.Name).ToListAsync(ct);
    public async Task<IReadOnlyList<Movie>> GetAvailableByGenreAsync(int id, int page, int pageSize, CancellationToken ct = default)
        => await MovieQuery().AsNoTracking().Include(m => m.Genre).Where(m => m.GenreId == id && m.IsAvailable)
            .OrderBy(m => m.Name).ThenBy(m => m.Genre!.Name).Skip((Math.Max(1, page)-1)*Math.Clamp(pageSize,1,100)).Take(Math.Clamp(pageSize,1,100)).ToListAsync(ct);
    public async Task<IReadOnlyList<MovieListItemVm>> GetMovieListAsync(CancellationToken ct = default)
        => await MovieQuery().AsNoTracking().Select(m => new MovieListItemVm(m.Name, m.Genre!.Name, m.IsAvailable)).ToListAsync(ct);
    public async Task<IReadOnlyList<GenreMovieCountVm>> GetMovieCountByGenreAsync(CancellationToken ct = default)
        => await genres.Query().AsNoTracking().Select(g => new GenreMovieCountVm(g.Id, g.Name, g.Movies.Count))
            .OrderByDescending(x => x.MovieCount).ThenBy(x => x.GenreName).ToListAsync(ct);
    public async Task<IReadOnlyList<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable, CancellationToken ct = default)
    {
        IQueryable<Movie> q = MovieQuery().AsNoTracking().Include(m => m.Genre);
        if (!string.IsNullOrWhiteSpace(keyword)) { var term = keyword.Trim().ToLower(); q = q.Where(m => m.Name.ToLower().Contains(term)); }
        if (genreId.HasValue) q = q.Where(m => m.GenreId == genreId.Value);
        if (onlyAvailable) q = q.Where(m => m.IsAvailable);
        return await q.OrderBy(m => m.Name).ToListAsync(ct);
    }
    public Task<bool> CanDeleteGenreAsync(int id, CancellationToken ct = default)
        => CanDeleteGenreCoreAsync(id, ct);
    private async Task<bool> CanDeleteGenreCoreAsync(int id, CancellationToken ct)
    {
        if (!await genres.Query().AnyAsync(g => g.Id == id, ct)) return false;
        return await genres.Query().Where(g => g.Id == id).AllAsync(g => !g.Movies.Any(), ct);
    }
    public async Task<IReadOnlyList<MostRentedMovieVm>> GetMostRentedMoviesAsync(int top, CancellationToken ct = default)
    {
        var counts = await rentals.QueryRentals().AsNoTracking().GroupBy(r => r.MovieId).Select(g => new { Id = g.Key, Count = g.Count() }).OrderByDescending(x => x.Count).Take(Math.Clamp(top,1,100)).ToListAsync(ct);
        var ids = counts.Select(x => x.Id).ToArray(); var byId = counts.ToDictionary(x => x.Id, x => x.Count);
        var found = await movies.Query().AsNoTracking().Where(m => ids.Contains(m.Id)).ToListAsync(ct);
        return found.OrderByDescending(m => byId[m.Id]).Select(m => new MostRentedMovieVm(m.Id, m.Name, byId[m.Id])).ToList();
    }
    public async Task<IReadOnlyList<Movie>> GetNeverRentedMoviesAsync(CancellationToken ct = default)
    {
        var rentedIds = await rentals.QueryRentals().AsNoTracking().Select(r => r.MovieId).Distinct().ToListAsync(ct);
        return await movies.Query().AsNoTracking().Where(m => !rentedIds.Contains(m.Id)).ToListAsync(ct);
    }
    public async Task<double> GetAverageRentalsPerCustomerAsync(CancellationToken ct = default)
        => await rentals.QueryCustomers().AnyAsync(ct) ? await rentals.QueryCustomers().Select(c => c.Rentals.Count).AverageAsync(ct) : 0;
}
