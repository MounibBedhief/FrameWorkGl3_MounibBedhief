using CinemaApp.Data;
using CinemaApp.Models;
using CinemaApp.ViewModels;
using CinemaApp.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Services;

public class RentalService(IMovieRepository catalog, IRentalRepository rentals) : IRentalService
{
    public async Task<int> EnsureCustomerAsync(string name, string? email, CancellationToken ct = default)
    {
        var existing = await rentals.QueryCustomers().AsNoTracking().FirstOrDefaultAsync(c => c.Email == email, ct);
        if (existing is not null) return existing.Id;
        var customer = new Customer { Name = string.IsNullOrWhiteSpace(name) ? email ?? "Client" : name, Email = email, MembershipTypeId = 1 };
        await rentals.AddCustomerAsync(customer, ct); await rentals.SaveChangesAsync(ct); return customer.Id;
    }
    public async Task<IReadOnlyList<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId, CancellationToken ct = default)
        => await GetRentalsAsync(customerId, null, ct);

    public async Task<IReadOnlyList<RentalHistoryItemVm>> GetLastRentalsAsync(int customerId, int n, CancellationToken ct = default)
        => await GetRentalsAsync(customerId, Math.Clamp(n, 1, 100), ct);

    private async Task<IReadOnlyList<RentalHistoryItemVm>> GetRentalsAsync(int customerId, int? take, CancellationToken ct)
    {
        IQueryable<Rental> query = rentals.QueryRentals().AsNoTracking().Where(r => r.CustomerId == customerId).OrderByDescending(r => r.RentedAt);
        if (take.HasValue) query = query.Take(take.Value);
        var rows = await query.Select(r => new { r.Id, r.MovieId, r.RentedAt }).ToListAsync(ct);
        var ids = rows.Select(r => r.MovieId).Distinct().ToArray();
        var titles = await catalog.Query().AsNoTracking().Where(m => ids.Contains(m.Id)).ToDictionaryAsync(m => m.Id, m => m.Name, ct);
        return rows.Select(r => new RentalHistoryItemVm(r.Id, r.MovieId, titles.GetValueOrDefault(r.MovieId, "Film supprimé"), r.RentedAt)).ToList();
    }
    public async Task<bool> RentAsync(int movieId, int customerId, CancellationToken ct = default)
    {
        // Atomic conditional update prevents two requests from claiming the same available movie.
        var changed = await catalog.Query().Where(m => m.Id == movieId && m.IsAvailable)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.IsAvailable, false), ct);
        if (changed == 0) return false;
        try
        {
            if (!await rentals.QueryCustomers().AnyAsync(c => c.Id == customerId, ct)) throw new InvalidOperationException("Profil client introuvable.");
            await rentals.AddRentalAsync(new Rental { MovieId = movieId, CustomerId = customerId, RentedAt = DateTime.UtcNow }, ct);
            await rentals.SaveChangesAsync(ct); return true;
        }
        catch
        {
            await catalog.Query().Where(m => m.Id == movieId && !m.IsAvailable)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.IsAvailable, true), ct);
            throw;
        }
    }
    public Task<IReadOnlyList<RentalHistoryItemVm>> GetHistoryForUserAsync(int id, CancellationToken ct = default) => GetRentalHistoryAsync(id, ct);
    public async Task<RentalHistoryItemVm?> GetOwnedRentalAsync(int rentalId, int customerId, CancellationToken ct = default)
        => (await GetRentalHistoryAsync(customerId, ct)).FirstOrDefault(r => r.RentalId == rentalId);
}
