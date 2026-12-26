using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CinemaApp.Data;

public class RentalDbContextFactory : IDesignTimeDbContextFactory<RentalDbContext>
{
    public RentalDbContext CreateDbContext(string[] args)
    {
        const string connectionString = "Server=localhost;Port=3306;Database=CinemaDb;User=mounib;Password=135354;";
        var options = new DbContextOptionsBuilder<RentalDbContext>()
            .UseMySql(connectionString, new MariaDbServerVersion(new Version(10, 11, 0)),
                mysql => mysql.MigrationsHistoryTable("__EFMigrationsHistory_Rental"))
            .Options;
        return new RentalDbContext(options);
    }
}
