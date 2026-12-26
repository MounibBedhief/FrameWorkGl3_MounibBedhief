using CinemaApp.Data;
using CinemaApp.Models;
using CinemaApp.Repositories;
using CinemaApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var connection = builder.Configuration.GetConnectionString("Catalog")
    ?? Environment.GetEnvironmentVariable("TP4_CATALOG_CONNECTION")
    ?? "Server=localhost;Port=3306;Database=CinemaDb;User=root;";
var rentalConnection = builder.Configuration.GetConnectionString("Rental")
    ?? Environment.GetEnvironmentVariable("TP4_RENTAL_CONNECTION") ?? connection;
var identityConnection = builder.Configuration.GetConnectionString("Identity")
    ?? Environment.GetEnvironmentVariable("TP4_IDENTITY_CONNECTION") ?? connection;
var serverVersion = ServerVersion.AutoDetect(connection);
builder.Services.AddDbContext<CatalogDbContext>(o => o.UseMySql(connection, serverVersion));
builder.Services.AddDbContext<RentalDbContext>(o => o.UseMySql(rentalConnection, ServerVersion.AutoDetect(rentalConnection),
    m => m.MigrationsHistoryTable("__EFMigrationsHistory_Rental")));
builder.Services.AddDbContext<AppIdentityDbContext>(o => o.UseMySql(identityConnection, ServerVersion.AutoDetect(identityConnection),
    m => m.MigrationsHistoryTable("__EFMigrationsHistory_Identity")));
// Generic repositories default to the catalogue. Rental repositories remain explicitly tied to RentalDbContext.
builder.Services.AddScoped<DbContext>(sp => sp.GetRequiredService<CatalogDbContext>());
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IRentalRepository, RentalRepository>();
builder.Services.AddScoped<IReviewRepository, MongoReviewRepository>();
builder.Services.AddScoped<IAppUnitOfWork, CatalogUnitOfWork>();
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(o => {
    o.SignIn.RequireConfirmedAccount = false;
    o.Password.RequiredLength = 8;
    o.Password.RequireDigit = true;
    o.Password.RequireUppercase = true;
    o.Password.RequireLowercase = false;
    o.Password.RequireNonAlphanumeric = false;
}).AddEntityFrameworkStores<AppIdentityDbContext>().AddDefaultTokenProviders();

var app = builder.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection(); app.UseStaticFiles(); app.UseRouting();
app.UseAuthentication(); app.UseAuthorization();
app.MapRazorPages();
app.MapControllerRoute("default", "{controller=Movie}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var role in new[] { "Admin", "Customer" })
        if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
    // Configure TP4_ADMIN_EMAIL and TP4_ADMIN_PASSWORD as environment variables; never store the password in source.
    var email = builder.Configuration["TP4_ADMIN_EMAIL"] ?? Environment.GetEnvironmentVariable("TP4_ADMIN_EMAIL");
    var password = builder.Configuration["TP4_ADMIN_PASSWORD"] ?? Environment.GetEnvironmentVariable("TP4_ADMIN_PASSWORD");
    if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
    {
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var admin = await users.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new ApplicationUser { UserName = email, Email = email, City = "" };
            var createResult = await users.CreateAsync(admin, password);
            if (!createResult.Succeeded)
            {
                app.Logger.LogError("Admin account creation failed: {Errors}",
                    string.Join("; ", createResult.Errors.Select(error => error.Description)));
                admin = null;
            }
        }
        if (admin is not null && !await users.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await users.AddToRoleAsync(admin, "Admin");
            if (!roleResult.Succeeded)
                app.Logger.LogError("Could not assign the Admin role: {Errors}",
                    string.Join("; ", roleResult.Errors.Select(error => error.Description)));
        }
    }
}
app.Run();
