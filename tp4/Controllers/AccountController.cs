using CinemaApp.Models;
using CinemaApp.Services;
using CinemaApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Controllers;

[AllowAnonymous]
public class AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, IRentalService rentals) : Controller
{
    [HttpGet] public IActionResult Register() => View(new RegisterVm());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVm input)
    {
        if (!ModelState.IsValid) return View(input);
        var user = new ApplicationUser { UserName = input.Email, Email = input.Email, City = input.City };
        var created = await users.CreateAsync(user, input.Password);
        if (!created.Succeeded) { foreach(var e in created.Errors) ModelState.AddModelError(string.Empty,e.Description); return View(input); }
        try
        {
            user.CustomerId = await rentals.EnsureCustomerAsync(input.Email, input.Email);
            var linked = await users.UpdateAsync(user);
            if (!linked.Succeeded) throw new InvalidOperationException("Could not link customer profile.");
            await users.AddToRoleAsync(user, "Customer");
            await signIn.SignInAsync(user, false);
            return RedirectToAction("Index", "Movie");
        }
        catch
        {
            // Compensate the first database write if creating/linking the customer fails.
            await users.DeleteAsync(user);
            ModelState.AddModelError(string.Empty, "Registration could not finish; please try again.");
            return View(input);
        }
    }
    [HttpGet] public IActionResult Login(string? returnUrl = null) => View(new LoginVm { ReturnUrl = returnUrl });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm input)
    {
        if (!ModelState.IsValid) return View(input);
        var result = await signIn.PasswordSignInAsync(input.Email, input.Password, input.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded) return LocalRedirect(input.ReturnUrl ?? Url.Action("Index", "Movie")!);
        ModelState.AddModelError(string.Empty, "Invalid login attempt."); return View(input);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout() { if (User.Identity?.IsAuthenticated != true) return Challenge(); await signIn.SignOutAsync(); return RedirectToAction("Index", "Movie"); }
    [HttpGet] public IActionResult AccessDenied() => View();
}
