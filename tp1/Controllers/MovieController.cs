using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Controllers;

[Route("Movie")]
public class MovieController : Controller
{
    private static readonly List<Customer> CustomerList =
    [
        new() { Id = 1, Name = "customer" }
    ];

    [HttpGet("")]
    public IActionResult Index()
    {
        Movie movie = new Movie
        {
            Id = 1,
            Name = "Movie 1",
        };
        var movies = new List<Movie>
        {
            new() { Id = 2, Name = "Movie 2" },
            new() { Id = 3, Name = "Movie 3" },
            new() { Id = 4, Name = "Movie 4" },
        };

        var viewModel = new MovieIndexViewModel
        {
            Movie = movie,
            Movies = movies
        };

        return View(viewModel);
    }

    [HttpGet("Customers")]
    public IActionResult Customers()
    {
        Movie movie = new Movie ()
        {
            Id = 1, Name = "film"
        };

        var ViewModel = new MovieCustomer
        {
            Movie = movie, Customer = CustomerList[0]
        };

        return View(ViewModel);
    }

    [HttpGet("CustomerDetails/{id:int}")]
    public IActionResult CustomerDetails(int id)
    {
        var customer = CustomerList.FirstOrDefault(customer => customer.Id == id);

        return customer is null
            ? Content("Client introuvable")
            : Content(customer.Name ?? string.Empty);
    }

    [HttpGet("Edit/{id:int}")]
    public IActionResult Edit(int id) => Content("Test Id " + id);

    [HttpGet("released/{year:int}/{month:int?}")]
    public IActionResult ByRelease(int year, int? month) =>
        Content(month.HasValue
            ? $"Movies released in {month.Value:D2}/{year}"
            : $"Movies released in {year}");
}