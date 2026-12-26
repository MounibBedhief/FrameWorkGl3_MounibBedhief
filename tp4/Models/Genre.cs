using System.ComponentModel.DataAnnotations;
namespace CinemaApp.Models;

public class Genre
{
    public int Id { get; set; }
    [Required, StringLength(60, MinimumLength = 2)] public string Name { get; set; } = string.Empty;
    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
