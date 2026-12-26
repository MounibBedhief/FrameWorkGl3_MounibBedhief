using CinemaApp.Models;
using CinemaApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaApp.Controllers;

public class MovieController(IMovieService service) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index(int? genreId, int page = 1, bool showEarlyToList = false)
    {
        page = Math.Max(1, page);
        ViewBag.Sql = service.GetPaginationSql(page, 5, genreId);
        if (showEarlyToList)
        {
            var early = await service.GetMoviePageWithEarlyToListAsync(page, 5);
            ViewBag.EarlySql = early.Sql;
        }
        var data = await service.GetMoviePageAsync(genreId, page, 5);
        ViewBag.Genres = new SelectList(await service.GetGenresAsync(), "Id", "Name", genreId);
        ViewBag.ShowEarlyToList = showEarlyToList;
        return View(data);
    }
    [AllowAnonymous]
    public async Task<IActionResult> Details(int id) { var movie = await service.GetByIdAsync(id); return movie is null ? NotFound() : View(movie); }
    [Authorize(Roles="Admin")]
    public async Task<IActionResult> Create() { ViewBag.Genres = new SelectList(await service.GetGenresAsync(), "Id", "Name"); return View(new Movie()); }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles="Admin")]
    public async Task<IActionResult> Create(Movie movie) { if (!ModelState.IsValid) { ViewBag.Genres = new SelectList(await service.GetGenresAsync(), "Id", "Name"); return View(movie); } await service.SaveMovieAsync(movie); return RedirectToAction(nameof(Index)); }
    [Authorize(Roles="Admin")]
    public async Task<IActionResult> Edit(int id) { var m=await service.GetByIdAsync(id); if(m is null)return NotFound(); ViewBag.Genres=new SelectList(await service.GetGenresAsync(),"Id","Name",m.GenreId); return View(m); }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles="Admin")]
    public async Task<IActionResult> Edit(int id, Movie movie) { if(id!=movie.Id)return BadRequest(); if(!ModelState.IsValid){ViewBag.Genres=new SelectList(await service.GetGenresAsync(),"Id","Name",movie.GenreId);return View(movie);} return await service.UpdateMovieAsync(movie)?RedirectToAction(nameof(Index)):NotFound(); }
    [Authorize(Roles="Admin")]
    public async Task<IActionResult> Delete(int id) { var m=await service.GetByIdAsync(id); return m is null?NotFound():View(m); }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles="Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id) => await service.DeleteMovieAsync(id)?RedirectToAction(nameof(Index)):NotFound();
}
