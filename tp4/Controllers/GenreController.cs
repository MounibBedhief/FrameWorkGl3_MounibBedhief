using CinemaApp.Models;
using CinemaApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace CinemaApp.Controllers;

[Authorize(Roles="Admin")]
public class GenreController(IMovieService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.GetAllGenresAsync());
    public IActionResult Create() => View();
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Genre genre) { if (!ModelState.IsValid)return View(genre); await service.AddGenreAsync(genre); return RedirectToAction(nameof(Index)); }
    [HttpGet] public async Task<IActionResult> Edit(int id) { var genre=(await service.GetAllGenresAsync()).FirstOrDefault(g=>g.Id==id); return genre is null?NotFound():View(genre); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id, Genre genre) { if(id!=genre.Id)return BadRequest(); if(!ModelState.IsValid)return View(genre); return await service.UpdateGenreAsync(genre)?RedirectToAction(nameof(Index)):NotFound(); }
    [HttpGet] public async Task<IActionResult> Delete(int id) { var genre=(await service.GetAllGenresAsync()).FirstOrDefault(g=>g.Id==id); if(genre is null)return NotFound(); ViewBag.CanDelete=await service.CanDeleteGenreAsync(id); return View(genre); }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(int id) { if(!await service.CanDeleteGenreAsync(id)) { TempData["GenreError"]="Un genre contenant des films ne peut pas être supprimé."; return RedirectToAction(nameof(Index)); } return await service.DeleteGenreAsync(id)?RedirectToAction(nameof(Index)):NotFound(); }
}
