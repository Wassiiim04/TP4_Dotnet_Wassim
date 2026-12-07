using DotnetTP.Models;
using Microsoft.EntityFrameworkCore;

namespace DotnetTP.Services
{
    public class RentalService
    {
        private readonly ApplicationDbContext _catalogDb;
        private readonly RentalDbContext _rentalDb;

        public RentalService(
            ApplicationDbContext catalogDb,
            RentalDbContext rentalDb)
        {
            _catalogDb = catalogDb;
            _rentalDb = rentalDb;
        }

        public async Task<(bool Success, string Message)> RentMovie(
            int movieId, int customerId)
        {
            var customerExists = await _rentalDb.Customers
                .AnyAsync(c => c.Id == customerId);

            if (!customerExists)
                return (false, "Client introuvable.");

            var updated = await _catalogDb.Movies
                .Where(m => m.Id == movieId && m.IsAvailable)
                .ExecuteUpdateAsync(s =>
                    s.SetProperty(m => m.IsAvailable, false));

            if (updated == 0)
                return (false, "Film introuvable ou déjà loué.");

            try
            {
                var rental = new Rental
                {
                    MovieId = movieId,
                    CustomerId = customerId,
                    RentedAt = DateTime.UtcNow
                };

                _rentalDb.Rentals.Add(rental);
                await _rentalDb.SaveChangesAsync();

                return (true, "Location effectuée avec succès.");
            }
            catch
            {
                await _catalogDb.Movies
                    .Where(m => m.Id == movieId)
                    .ExecuteUpdateAsync(s =>
                        s.SetProperty(m => m.IsAvailable, true));

                return (false, "Erreur lors de la location.");
            }
        }
    }
}