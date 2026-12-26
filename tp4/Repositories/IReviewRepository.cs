namespace CinemaApp.Repositories;

// MongoDB documents do not participate in an EF DbContext/DbSet contract.
public interface IReviewRepository
{
    Task<IReadOnlyList<ReviewDocument>> GetForMovieAsync(int movieId, CancellationToken ct = default);
}

public sealed record ReviewDocument(string Id, int MovieId, string UserId, int Rating, string Comment, DateTime CreatedAt);
