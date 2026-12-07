using DotnetTP.Models;
using DotnetTP.ViewModels;
using Microsoft.EntityFrameworkCore;
using TP4_Dotnet.Repositories;

namespace DotnetTP.Services
{
    public interface IMovieService
    {
        Task<IReadOnlyList<Movie>> GetByGenreNameAsync(string genreName);
        Task<IReadOnlyList<Movie>> GetAllOrderedAsync();
        Task<IReadOnlyList<Movie>> GetByGenreIdAsync(int genreId);
        Task<PagedResult<Movie>> GetAvailableByGenreAsync(int genreId, string? sortOrder, int page, int pageSize);
        Task<List<Movie>> GetAvailableByGenreTooEarlyAsync(int genreId, int pageSize);
    }

    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movies;
        private readonly ILogger<MovieService> _logger;

        public MovieService(IMovieRepository movies, ILogger<MovieService> logger)
            => (_movies, _logger) = (movies, logger);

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
    }
}