using MongoDB.Bson;
using MongoDB.Driver;

namespace CinemaApp.Repositories;

public sealed class MongoReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<BsonDocument> _reviews;
    public MongoReviewRepository(IConfiguration configuration)
    {
        var client = new MongoClient(configuration["MongoDb:ConnectionString"] ?? Environment.GetEnvironmentVariable("TP4_MONGO_CONNECTION") ?? "mongodb://localhost:27017");
        var database = client.GetDatabase(configuration["MongoDb:DatabaseName"] ?? "CinemaReviews");
        _reviews = database.GetCollection<BsonDocument>(configuration["MongoDb:ReviewsCollectionName"] ?? "reviews");
    }
    public async Task<IReadOnlyList<ReviewDocument>> GetForMovieAsync(int movieId, CancellationToken ct = default)
    {
        var docs = await _reviews.Find(Builders<BsonDocument>.Filter.Eq("MovieId", movieId)).ToListAsync(ct);
        return docs.Select(d => new ReviewDocument(d.GetValue("_id", ObjectId.Empty).ToString() ?? string.Empty, movieId,
            d.GetValue("UserId", "").AsString, d.GetValue("Rating", 0).ToInt32(), d.GetValue("Comment", "").AsString,
            d.GetValue("CreatedAt", DateTime.MinValue).ToUniversalTime())).ToList();
    }
}
