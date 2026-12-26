using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CinemaApp.Data;

internal static class DesignTimeDatabase
{
    internal static string Connection(string key, string fallback)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<CatalogDesignFactory>(optional: true)
            .AddEnvironmentVariables()
            .Build();
        return configuration.GetConnectionString(key)
            ?? configuration[$"TP4_{key.ToUpperInvariant()}_CONNECTION"]
            ?? fallback;
    }
    internal static ServerVersion Version => new MariaDbServerVersion(new Version(10, 11, 0));
}

public sealed class CatalogDesignFactory : IDesignTimeDbContextFactory<CatalogDbContext>
{
    public CatalogDbContext CreateDbContext(string[] args)
    {
        var connection = DesignTimeDatabase.Connection("Catalog", "Server=localhost;Port=3306;Database=CinemaDb;User=root;");
        return new CatalogDbContext(new DbContextOptionsBuilder<CatalogDbContext>().UseMySql(connection, DesignTimeDatabase.Version).Options);
    }
}
public sealed class RentalDesignFactory : IDesignTimeDbContextFactory<RentalDbContext>
{
    public RentalDbContext CreateDbContext(string[] args)
    {
        var connection = DesignTimeDatabase.Connection("Rental", "Server=localhost;Port=3306;Database=CinemaDb;User=root;");
        return new RentalDbContext(new DbContextOptionsBuilder<RentalDbContext>().UseMySql(connection, DesignTimeDatabase.Version, o => o.MigrationsHistoryTable("__EFMigrationsHistory_Rental")).Options);
    }
}
public sealed class IdentityDesignFactory : IDesignTimeDbContextFactory<AppIdentityDbContext>
{
    public AppIdentityDbContext CreateDbContext(string[] args)
    {
        var connection = DesignTimeDatabase.Connection("Identity", "Server=localhost;Port=3306;Database=CinemaDb;User=root;");
        return new AppIdentityDbContext(new DbContextOptionsBuilder<AppIdentityDbContext>().UseMySql(connection, DesignTimeDatabase.Version, o => o.MigrationsHistoryTable("__EFMigrationsHistory_Identity")).Options);
    }
}
