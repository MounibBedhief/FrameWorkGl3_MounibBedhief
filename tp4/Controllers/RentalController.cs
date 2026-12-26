using System.Security.Claims;
using CinemaApp.Models;
using CinemaApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Controllers;

[Authorize]
public class RentalController(IRentalService rentals, UserManager<ApplicationUser> users) : Controller
{
    [HttpPost("/Rental/Louer/{movieId:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Louer(int movieId)
    {
        var userId = users.GetUserId(User);
        var user = await users.FindByIdAsync(userId!);
        if (user is null) return Challenge();
        if (user.CustomerId is null)
        {
            // On-demand linking avoids an orphan customer if registration's second database write fails.
            user.CustomerId = await rentals.EnsureCustomerAsync(user.Email ?? user.UserName ?? "Client", user.Email);
            await users.UpdateAsync(user);
        }
        try { if (!await rentals.RentAsync(movieId, user.CustomerId.Value)) TempData["RentalError"] = "Ce film n'existe pas ou n'est plus disponible."; }
        catch { TempData["RentalError"] = "La location a échoué. Réessayez."; }
        return RedirectToAction(nameof(MesLocations));
    }
    public async Task<IActionResult> MesLocations()
    {
        var user = await users.FindByIdAsync(users.GetUserId(User)!);
        if (user?.CustomerId is null) return View(Array.Empty<CinemaApp.ViewModels.RentalHistoryItemVm>());
        return View(await rentals.GetHistoryForUserAsync(user.CustomerId.Value));
    }
    public async Task<IActionResult> Details(int id)
    {
        var user = await users.FindByIdAsync(users.GetUserId(User)!);
        if (user?.CustomerId is null) return Forbid();
        var rental = await rentals.GetOwnedRentalAsync(id, user.CustomerId.Value);
        return rental is null ? NotFound() : View(rental);
    }
}
