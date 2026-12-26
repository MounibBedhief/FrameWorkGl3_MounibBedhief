namespace AspCoreFirstApp.Models;

public class MovieIndexViewModel
{
    public Movie? Movie { get; set; }
    public IEnumerable<Movie> Movies { get; set; } = [];
}