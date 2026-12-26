using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaApp.Data;      // where ApplicationDbContext lives
using CinemaApp.Models;
using CinemaApp.Services;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AspCoreFirstApp.Controllers;

[Route("Movie")]
public class MovieController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly RentalService _rentalService;

    public MovieController(ApplicationDbContext db, RentalService rentalService)
    {
        _db = db;
        _rentalService = rentalService;
    }


    [HttpGet("")]
    public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        IQueryable<Movie> query = _db.Movies.AsNoTracking().Include(m => m.Genre);
        query = sortOrder switch
        {
            "name_desc" => query.OrderByDescending(m => m.Name),
            "genre" => query.OrderBy(m => m.Genre!.Name).ThenBy(m => m.Name),
            "genre_desc" => query.OrderByDescending(m => m.Genre!.Name).ThenBy(m => m.Name),
            _ => query.OrderBy(m => m.Name)
        };

        var totalCount = await _db.Movies.CountAsync();
        var movies = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return View(new MovieIndexViewModel
        {
            Movies = movies,
            SortOrder = sortOrder,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        });
    }


    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var movie = await _db.Movies
            .AsNoTracking()
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie is null) return NotFound();
        return View(movie);
    }




    [HttpGet("Create")]
    public async Task<IActionResult> Create()
    {
        await LoadGenresAsync();
        return View(new Movie());
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (ModelState.IsValid && !await _db.Genres.AnyAsync(g => g.Id == movie.GenreId))
            ModelState.AddModelError(nameof(movie.GenreId), "Le genre sélectionné n'existe pas.");
        if (!ModelState.IsValid)
        {
            await LoadGenresAsync();
            return View(movie);
        }
        movie.IsAvailable = true;
        _db.Movies.Add(movie);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _db.Movies.FindAsync(id);
        if (movie is null) return NotFound();
        await LoadGenresAsync();
        return View(movie);
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie)
    {
        if (id != movie.Id) return BadRequest();
        if (ModelState.IsValid && !await _db.Genres.AnyAsync(g => g.Id == movie.GenreId))
            ModelState.AddModelError(nameof(movie.GenreId), "Le genre sélectionné n'existe pas.");
        if (!ModelState.IsValid)
        {
            await LoadGenresAsync();
            return View(movie);
        }

        var existingMovie = await _db.Movies.FindAsync(id);
        if (existingMovie is null) return NotFound();
        existingMovie.Name = movie.Name;
        existingMovie.GenreId = movie.GenreId;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _db.Movies.AsNoTracking().Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
        return movie is null ? NotFound() : View(movie);
    }

    [HttpPost("Delete/{id:int}")]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _db.Movies.FindAsync(id);
        if (movie is null) return NotFound();
        _db.Movies.Remove(movie);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Rent/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int id, int customerId)
    {
        var result = await _rentalService.RentAsync(id, customerId);
        if (!result.Succeeded) TempData["RentalError"] = result.Error;
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task LoadGenresAsync() =>
        ViewBag.Genres = new SelectList(await _db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync(), "Id", "Name");

    [HttpGet("released/{year:int}/{month:int?}")]
    public IActionResult ByRelease(int year, int? month) =>
        Content(month.HasValue
            ? $"Movies released in {month.Value:D2}/{year}"
            : $"Movies released in {year}");
}
