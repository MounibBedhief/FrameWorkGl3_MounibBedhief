using CinemaApp.Data;
using CinemaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Services;

public sealed record RentalResult(bool Succeeded, string? Error = null);

public class RentalService(ApplicationDbContext catalog, RentalDbContext rentals)
{
    public async Task<RentalResult> RentAsync(int movieId, int customerId, CancellationToken cancellationToken = default)
    {

        var claimed = await catalog.Movies
            .Where(m => m.Id == movieId && m.IsAvailable)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.IsAvailable, false), cancellationToken);
        if (claimed == 0)
            return new RentalResult(false, "Ce film n'existe pas ou n'est plus disponible.");

        try
        {
            if (!await rentals.Customers.AnyAsync(c => c.Id == customerId, cancellationToken))
                throw new InvalidOperationException("Le client sélectionné est introuvable.");
            rentals.Rentals.Add(new Rental { MovieId = movieId, CustomerId = customerId, RentedAt = DateTime.UtcNow });
            await rentals.SaveChangesAsync(cancellationToken);
            return new RentalResult(true);
        }
        catch (Exception ex)
        {
        
            await catalog.Movies.Where(m => m.Id == movieId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.IsAvailable, true), cancellationToken);
            return new RentalResult(false, $"La location a échoué : {ex.Message}");
        }
    }
}
