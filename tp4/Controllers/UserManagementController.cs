using CinemaApp.Models;
using CinemaApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CinemaApp.Controllers;

[Authorize(Roles="Admin")]
public class UserManagementController(UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index() => View(await users.Users.OrderBy(u => u.Email).Select(u => new UserListItemVm(u.Email, u.City)).ToListAsync());
}
