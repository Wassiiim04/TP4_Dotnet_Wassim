using DotnetTP.Models;
using DotnetTP.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace TP4_Dotnet.Repositories
{
    public interface IReviewRepository
    {
        Task<IReadOnlyList<Review>> GetByMovieIdAsync(int movieId);
        Task AddAsync(Review review);
        Task<double> GetAverageRatingAsync(int movieId);
    }

    public class ReviewRepository : IReviewRepository
    {
        private readonly IMongoCollection<Review> _col;

        public ReviewRepository(IOptions<MongoDbSettings> settings)
        {
            var s = settings.Value;
            var client = new MongoClient(s.ConnectionString);
            var database = client.GetDatabase(s.DatabaseName);
            _col = database.GetCollection<Review>(s.ReviewsCollectionName);
        }

        public async Task<IReadOnlyList<Review>> GetByMovieIdAsync(int movieId) =>
            await _col.Find(r => r.MovieId == movieId).ToListAsync();

        public Task AddAsync(Review review) => _col.InsertOneAsync(review);

        public async Task<double> GetAverageRatingAsync(int movieId)
        {
            var ratings = await _col.Find(r => r.MovieId == movieId)
                                    .Project(r => r.Rating).ToListAsync();
            return ratings.Count == 0 ? 0 : ratings.Average();
        }
    }
}