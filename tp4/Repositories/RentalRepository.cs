using CinemaApp.Data;
using CinemaApp.Models;
using Microsoft.EntityFrameworkCore;
namespace CinemaApp.Repositories;
public sealed class RentalRepository(RentalDbContext db) : IRentalRepository
{
    public IQueryable<Rental> QueryRentals() => db.Rentals;
    public IQueryable<Customer> QueryCustomers() => db.Customers;
    public Task AddRentalAsync(Rental rental, CancellationToken ct = default) => db.Rentals.AddAsync(rental, ct).AsTask();
    public Task AddCustomerAsync(Customer customer, CancellationToken ct = default) => db.Customers.AddAsync(customer, ct).AsTask();
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
