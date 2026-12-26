using CinemaApp.ViewModels;
namespace CinemaApp.Services;
public interface IRentalService
{
    Task<IReadOnlyList<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId, CancellationToken ct = default);
    Task<IReadOnlyList<RentalHistoryItemVm>> GetLastRentalsAsync(int customerId, int n, CancellationToken ct = default);
    Task<bool> RentAsync(int movieId, int customerId, CancellationToken ct = default);
    Task<int> EnsureCustomerAsync(string name, string? email, CancellationToken ct = default);
    Task<IReadOnlyList<RentalHistoryItemVm>> GetHistoryForUserAsync(int customerId, CancellationToken ct = default);
    Task<RentalHistoryItemVm?> GetOwnedRentalAsync(int rentalId, int customerId, CancellationToken ct = default);
}
