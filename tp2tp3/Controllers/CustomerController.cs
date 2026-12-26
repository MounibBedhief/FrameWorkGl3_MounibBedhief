using CinemaApp.Data;
using CinemaApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Controllers;

public class CustomerController(RentalDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var query = db.Customers.AsNoTracking().Include(c => c.MembershipType).OrderBy(c => c.Name);
        ViewBag.Sql = query.ToQueryString();
        return View(await query.ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadMembershipsAsync();
        return View(new Customer());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer customer)
    {
        if (ModelState.IsValid && !await db.MembershipTypes.AnyAsync(m => m.Id == customer.MembershipTypeId))
            ModelState.AddModelError(nameof(customer.MembershipTypeId), "Veuillez choisir un abonnement valide.");
        if (!ModelState.IsValid)
        {
            ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            await LoadMembershipsAsync();
            return View(customer);
        }
        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadMembershipsAsync() =>
        ViewBag.Memberships = new SelectList(await db.MembershipTypes.AsNoTracking().OrderBy(m => m.Name).ToListAsync(), "Id", "Name");
}
