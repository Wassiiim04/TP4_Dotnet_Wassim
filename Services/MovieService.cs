using DotnetTP.Models;
using DotnetTP.ViewModels;
using Microsoft.EntityFrameworkCore;
using TP4_Dotnet.Repositories;
using TP4_Dotnet.Services.Interfaces;

namespace DotnetTP.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movies;
        private readonly IGenericRepository<Genre> _genres;
        private readonly IGenericRepository<Rental> _rentals;
        private readonly IGenericRepository<Customer> _customers;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IReviewRepository _reviews;
        private readonly ILogger<MovieService> _logger;

        public MovieService(
            IMovieRepository movies,
            IGenericRepository<Genre> genres,
            IGenericRepository<Rental> rentals,
            IGenericRepository<Customer> customers,
            IUnitOfWork unitOfWork,
            IReviewRepository reviews,
            ILogger<MovieService> logger)
            => (_movies, _genres, _rentals, _customers, _unitOfWork, _reviews, _logger) =
                (movies, genres, rentals, customers, unitOfWork, reviews, logger);

        public async Task<IReadOnlyList<Movie>> GetByGenreNameAsync(string genreName) =>
            await _movies.Query().AsNoTracking().Include(m => m.Genre)
                        .Where(m => m.Genre!.Name == genreName)
                        .ToListAsync();

        public async Task<IReadOnlyList<Movie>> GetAllOrderedAsync() =>
            await _movies.Query().AsNoTracking().Include(m => m.Genre)
                        .OrderBy(m => m.Name).ThenBy(m => m.Genre!.Name)
                        .ToListAsync();

        public Task<IReadOnlyList<Movie>> GetByGenreIdAsync(int genreId) =>
            _movies.GetByGenreAsync(genreId);

        public async Task<PagedResult<Movie>> GetAvailableByGenreAsync(int genreId, string? sortOrder, int page, int pageSize)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);

            var query = _movies.Query().AsNoTracking().Include(m => m.Genre)
                            .Where(m => m.GenreId == genreId && m.IsAvailable);

            var total = await query.CountAsync();

            query = sortOrder == "name_desc"
                ? query.OrderByDescending(m => m.Name)
                : query.OrderBy(m => m.Name);

            query = query.Skip((page - 1) * pageSize).Take(pageSize);

            _logger.LogWarning("SQL n°4:\n{Sql}", query.ToQueryString());

            return new PagedResult<Movie>(await query.ToListAsync(), page, pageSize, total);
        }

        public async Task<List<Movie>> GetAvailableByGenreTooEarlyAsync(int genreId, int pageSize)
        {
            var q = _movies.Query().AsNoTracking().Include(m => m.Genre);
            _logger.LogWarning("SQL too early:\n{Sql}", q.ToQueryString());

            var all = await q.ToListAsync();
            return all.Where(m => m.GenreId == genreId && m.IsAvailable)
                    .OrderBy(m => m.Name).Take(pageSize).ToList();
        }

        public async Task<IReadOnlyList<MovieListItemVm>> GetMovieListAsync() =>
            await _movies.Query().AsNoTracking()
                .Select(m => new MovieListItemVm(m.Name, m.Genre!.Name, m.IsAvailable))
                .ToListAsync();

        public async Task<IReadOnlyList<MovieCountByGenreVm>> GetMovieCountByGenreAsync() =>
            await _genres.Query().AsNoTracking()
                .GroupJoin(
                    _movies.Query().AsNoTracking(),
                    genre => genre.Id,
                    movie => movie.GenreId,
                    (genre, movies) => new
                    {
                        genre.Id,
                        genre.Name,
                        MovieCount = movies.Count()
                    })
                .OrderByDescending(item => item.MovieCount)
                .ThenBy(item => item.Name)
                .Select(item => new MovieCountByGenreVm(item.Id, item.Name, item.MovieCount))
                .ToListAsync();

        public async Task<IReadOnlyList<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable)
        {
            IQueryable<Movie> query = _movies.Query().AsNoTracking().Include(m => m.Genre);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var normalizedKeyword = keyword.Trim().ToLower();
                query = query.Where(m => m.Name != null && m.Name.ToLower().Contains(normalizedKeyword));
            }

            if (genreId.HasValue)
                query = query.Where(m => m.GenreId == genreId.Value);

            if (onlyAvailable)
                query = query.Where(m => m.IsAvailable);

            return await query.OrderBy(m => m.Name).ToListAsync();
        }

        public Task<bool> CanDeleteGenreAsync(int genreId) =>
            _movies.Query().AsNoTracking().AllAsync(m => m.GenreId != genreId);

        public async Task<IReadOnlyList<RentalHistoryItemVm>> GetLastRentalsAsync(int customerId, int count)
        {
            count = Math.Max(count, 0);
            var rentals = await _rentals.Query().AsNoTracking()
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RentedAt)
                .Take(count)
                .Select(r => new { r.MovieId, r.RentedAt })
                .ToListAsync();

            var movieIds = rentals.Select(r => r.MovieId).Distinct().ToList();
            var titles = await _movies.Query().AsNoTracking()
                .Where(m => movieIds.Contains(m.Id))
                .ToDictionaryAsync(m => m.Id, m => m.Name ?? "");

            return rentals
                .Where(r => titles.ContainsKey(r.MovieId))
                .Select(r => new RentalHistoryItemVm(titles[r.MovieId], r.RentedAt))
                .ToList();
        }

        public async Task<IReadOnlyList<MostRentedMovieVm>> GetMostRentedMoviesAsync(int top)
        {
            top = Math.Max(top, 0);
            var counts = await _rentals.Query().AsNoTracking()
                .GroupBy(r => r.MovieId)
                .Select(group => new { MovieId = group.Key, RentalCount = group.Count() })
                .OrderByDescending(item => item.RentalCount)
                .Take(top)
                .ToListAsync();

            var movieIds = counts.Select(item => item.MovieId).ToList();
            var movies = await _movies.Query().AsNoTracking()
                .Where(movie => movieIds.Contains(movie.Id))
                .ToDictionaryAsync(movie => movie.Id, movie => movie.Name ?? "");

            return counts
                .Where(item => movies.ContainsKey(item.MovieId))
                .Select(item => new MostRentedMovieVm(movies[item.MovieId], item.RentalCount))
                .ToList();
        }

        public async Task<IReadOnlyList<Movie>> GetNeverRentedMoviesAsync()
        {
            var rentedMovieIds = await _rentals.Query().AsNoTracking()
                .Select(r => r.MovieId)
                .Distinct()
                .ToListAsync();

            return await _movies.Query().AsNoTracking().Include(m => m.Genre)
                .Where(m => !rentedMovieIds.Contains(m.Id))
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<double> GetAverageRentalsPerCustomerAsync()
        {
            var customerCount = await _customers.Query().AsNoTracking().CountAsync();
            if (customerCount == 0)
                return 0;

            return await _customers.Query().AsNoTracking()
                .GroupJoin(
                    _rentals.Query().AsNoTracking(),
                    customer => customer.Id,
                    rental => rental.CustomerId,
                    (customer, rentals) => (double)rentals.Count())
                .AverageAsync();
        }

        public async Task<IReadOnlyList<Movie>> GetCatalogAsync() =>
            await _movies.Query().AsNoTracking().Include(m => m.Genre)
                .OrderBy(m => m.Name).ToListAsync();

        public async Task<IReadOnlyList<Genre>> GetGenresAsync() =>
            await _genres.GetAllAsync();

        public Task<Movie?> GetMovieAsync(int id) =>
            _movies.Query().AsNoTracking().Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<MovieDetailsViewModel?> GetMovieDetailsAsync(int id)
        {
            var movie = await GetMovieAsync(id);
            if (movie is null)
                return null;

            var customers = await _customers.GetAllAsync();
            var reviews = await _reviews.GetByMovieIdAsync(id);
            var averageRating = await _reviews.GetAverageRatingAsync(id);

            return new MovieDetailsViewModel
            {
                Movie = movie,
                Customers = customers.ToList(),
                Reviews = reviews.ToList(),
                AverageRating = averageRating
            };
        }

        public async Task CreateMovieAsync(Movie movie)
        {
            movie.IsAvailable = true;
            await _movies.AddAsync(movie);
            await _unitOfWork.SaveCatalogAsync();
        }

        public async Task UpdateMovieAsync(Movie movie)
        {
            _movies.Update(movie);
            await _unitOfWork.SaveCatalogAsync();
        }

        public async Task DeleteMovieAsync(int id)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie is null)
                return;

            _movies.Remove(movie);
            await _unitOfWork.SaveCatalogAsync();
        }

        public async Task AddReviewAsync(
            int movieId, int rating, string comment, string? tags, bool spoiler, string? language)
        {
            var review = new Review
            {
                MovieId = movieId,
                Rating = rating,
                Comment = comment,
                Tags = string.IsNullOrWhiteSpace(tags)
                    ? new List<string>()
                    : tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(tag => tag.Trim())
                        .ToList(),
                Spoiler = spoiler,
                Language = string.IsNullOrWhiteSpace(language) ? "fr" : language
            };

            await _reviews.AddAsync(review);
        }
    }
}
