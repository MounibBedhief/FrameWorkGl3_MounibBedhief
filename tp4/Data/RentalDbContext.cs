using CinemaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Data;

public class RentalDbContext(DbContextOptions<RentalDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<MembershipType> MembershipTypes => Set<MembershipType>();
    public DbSet<Rental> Rentals => Set<Rental>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Customer>()
            .HasOne(c => c.MembershipType).WithMany(m => m.Customers)
            .HasForeignKey(c => c.MembershipTypeId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Rental>()
            .HasOne(r => r.Customer).WithMany(c => c.Rentals)
            .HasForeignKey(r => r.CustomerId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MembershipType>().HasData(
            new MembershipType { Id = 1, Name = "Standard", DiscountPercent = 0 },
            new MembershipType { Id = 2, Name = "Premium", DiscountPercent = 10 },
            new MembershipType { Id = 3, Name = "Gold", DiscountPercent = 20 });
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Amal Ben Salah", Email = "amal@example.com", MembershipTypeId = 2 },
            new Customer { Id = 2, Name = "Youssef Trabelsi", Email = "youssef@example.com", MembershipTypeId = 1 });
    }
}
