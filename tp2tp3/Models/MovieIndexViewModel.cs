namespace CinemaApp.Models;

public class MovieIndexViewModel
{
    public IReadOnlyList<Movie> Movies { get; init; } = Array.Empty<Movie>();
    public string? SortOrder { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}
