using DotnetTP.Models;
using DotnetTP.ViewModels;
using Microsoft.EntityFrameworkCore;
using TP4_Dotnet.Repositories;
using TP4_Dotnet.Services.Interfaces;

namespace DotnetTP.Services
{
    public class RentalService : IRentalService
    {
        private readonly IGenericRepository<Customer> _customers;
        private readonly IGenericRepository<Rental> _rentals;
        private readonly IMovieRepository _movies;
        private readonly IUnitOfWork _unitOfWork;

        public RentalService(
            IGenericRepository<Customer> customers,
            IGenericRepository<Rental> rentals,
            IMovieRepository movies,
            IUnitOfWork unitOfWork)
        {
            _customers = customers;
            _rentals = rentals;
            _movies = movies;
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId)
        {
            // The rental and catalog data live in different databases, so execute
            // one query per context and combine the small result sets in memory.
            var rentalRows = await _rentals.Query().AsNoTracking()
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RentedAt)
                .Select(r => new { r.Id, r.MovieId, r.RentedAt })
                .ToListAsync();

            var movieIds = rentalRows.Select(r => r.MovieId).Distinct().ToList();
            var movieTitles = await _movies.Query().AsNoTracking()
                .Where(m => movieIds.Contains(m.Id))
                .ToDictionaryAsync(m => m.Id, m => m.Name ?? "");

            return rentalRows
                .Where(r => movieTitles.ContainsKey(r.MovieId))
                .Select(r => new RentalHistoryItemVm(r.Id, r.MovieId, movieTitles[r.MovieId], r.RentedAt))
                .ToList();
        }

        public async Task<RentalHistoryItemVm?> GetRentalDetailsAsync(int rentalId, int customerId)
        {
            var rental = await _rentals.Query().AsNoTracking()
                .Where(item => item.Id == rentalId && item.CustomerId == customerId)
                .Select(item => new { item.Id, item.MovieId, item.RentedAt })
                .FirstOrDefaultAsync();
            if (rental is null)
                return null;

            var title = await _movies.Query().AsNoTracking()
                .Where(movie => movie.Id == rental.MovieId)
                .Select(movie => movie.Name)
                .FirstOrDefaultAsync();
            if (title is null)
                return null;

            return new RentalHistoryItemVm(rental.Id, rental.MovieId, title, rental.RentedAt);
        }

        public async Task<(bool Success, string Message)> RentMovie(
            int movieId, int customerId)
        {
            var customerExists = await _customers.Query().AsNoTracking()
                .AnyAsync(c => c.Id == customerId);

            if (!customerExists)
                return (false, "Client introuvable.");

            var updated = await _movies.TryMarkUnavailableAsync(movieId);

            if (!updated)
                return (false, "Film introuvable ou déjà loué.");

            try
            {
                var rental = new Rental
                {
                    MovieId = movieId,
                    CustomerId = customerId,
                    RentedAt = DateTime.UtcNow
                };

                await _rentals.AddAsync(rental);
                await _unitOfWork.SaveRentalAsync();

                return (true, "Location effectuée avec succès.");
            }
            catch
            {
                await _movies.MarkAvailableAsync(movieId);

                return (false, "Erreur lors de la location.");
            }
        }
    }
}
