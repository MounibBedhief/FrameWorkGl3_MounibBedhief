using CinemaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Data;

public class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Movie>().HasOne(m => m.Genre).WithMany(g => g.Movies)
            .HasForeignKey(m => m.GenreId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Movie>().Property<byte[]>("Version").IsRowVersion();
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Action" }, new Genre { Id = 2, Name = "Drame" }, new Genre { Id = 3, Name = "Comédie" });
        modelBuilder.Entity<Movie>().HasData(
            new Movie { Id = 1, Name = "Inception", GenreId = 1, IsAvailable = true },
            new Movie { Id = 2, Name = "Gladiator", GenreId = 1, IsAvailable = true },
            new Movie { Id = 3, Name = "Intouchables", GenreId = 3, IsAvailable = true });
    }
}
