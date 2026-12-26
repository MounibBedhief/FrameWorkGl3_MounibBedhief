using Microsoft.AspNetCore.Identity;

namespace CinemaApp.Models;

public class ApplicationUser : IdentityUser
{
    public string City { get; set; } = string.Empty;
    // Customer lives in a separate database; this is an application-level reference.
    public int? CustomerId { get; set; }
}
