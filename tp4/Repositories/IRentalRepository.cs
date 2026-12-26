using CinemaApp.Models;
namespace CinemaApp.Repositories;
public interface IRentalRepository
{
    IQueryable<Rental> QueryRentals();
    IQueryable<Customer> QueryCustomers();
    Task AddRentalAsync(Rental rental, CancellationToken ct = default);
    Task AddCustomerAsync(Customer customer, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
