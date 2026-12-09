using DotnetTP.Models;
using DotnetTP.ViewModels;
using Microsoft.EntityFrameworkCore;
using TP4_Dotnet.Repositories;

namespace TP4_Dotnet.Services.Interfaces
{
    public interface IMovieService
    {
        Task<IReadOnlyList<Movie>> GetByGenreNameAsync(string genreName);
        Task<IReadOnlyList<Movie>> GetAllOrderedAsync();
        Task<IReadOnlyList<Movie>> GetByGenreIdAsync(int genreId);
        Task<PagedResult<Movie>> GetAvailableByGenreAsync(int genreId, string? sortOrder, int page, int pageSize);
        Task<List<Movie>> GetAvailableByGenreTooEarlyAsync(int genreId, int pageSize);
        Task<IReadOnlyList<MovieListItemVm>> GetMovieListAsync();
        Task<IReadOnlyList<MovieCountByGenreVm>> GetMovieCountByGenreAsync();
        Task<IReadOnlyList<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable);
        Task<bool> CanDeleteGenreAsync(int genreId);
        Task<IReadOnlyList<RentalHistoryItemVm>> GetLastRentalsAsync(int customerId, int count);
        Task<IReadOnlyList<MostRentedMovieVm>> GetMostRentedMoviesAsync(int top);
        Task<IReadOnlyList<Movie>> GetNeverRentedMoviesAsync();
        Task<double> GetAverageRentalsPerCustomerAsync();
        Task<IReadOnlyList<Movie>> GetCatalogAsync();
        Task<IReadOnlyList<Genre>> GetGenresAsync();
        Task<Movie?> GetMovieAsync(int id);
        Task<MovieDetailsViewModel?> GetMovieDetailsAsync(int id);
        Task CreateMovieAsync(Movie movie);
        Task UpdateMovieAsync(Movie movie);
        Task DeleteMovieAsync(int id);
        Task AddReviewAsync(int movieId, int rating, string comment, string? tags, bool spoiler, string? language);
    }
}
