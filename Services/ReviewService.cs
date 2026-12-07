
using DotnetTP.Models;
using DotnetTP.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace DotnetTP.Services
{
    public class ReviewService
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewService(IOptions<MongoDbSettings> settings)
        {
            var mongoSettings = settings.Value;

            var client = new MongoClient(mongoSettings.ConnectionString);
            var database = client.GetDatabase(mongoSettings.DatabaseName);

            _reviews = database.GetCollection<Review>(
                mongoSettings.ReviewsCollectionName);
        }

        public async Task<List<Review>> GetReviewsByMovieIdAsync(int movieId)
        {
            return await _reviews
                .Find(r => r.MovieId == movieId)
                .ToListAsync();
        }

        public async Task AddReviewAsync(Review review)
        {
            await _reviews.InsertOneAsync(review);
        }

        public async Task<double> GetAverageRatingAsync(int movieId)
        {
            var reviews = await _reviews
                .Find(r => r.MovieId == movieId)
                .ToListAsync();
            return reviews.Count == 0
                ? 0
                : reviews.Average(r => r.Rating);
        }
    }
}
