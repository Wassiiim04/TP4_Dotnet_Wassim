using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetTP;
using DotnetTP.Models;
using Microsoft.EntityFrameworkCore;

namespace TP4_Dotnet.Repositories
{
    public class MovieRepository : GenericRepository<Movie, ApplicationDbContext>, IMovieRepository
    {
        public MovieRepository(ApplicationDbContext ctx) : base(ctx) { }

        public async Task<IReadOnlyList<Movie>> GetByGenreAsync(int genreId) =>
            await _set.AsNoTracking().Include(m => m.Genre)
                    .Where(m => m.GenreId == genreId).ToListAsync();

        public async Task<IReadOnlyList<Movie>> GetAvailableAsync() =>
            await _set.AsNoTracking().Include(m => m.Genre)
                    .Where(m => m.IsAvailable).ToListAsync();

        public async Task<bool> TryMarkUnavailableAsync(int movieId)
        {
            var movie = await _set.SingleOrDefaultAsync(m => m.Id == movieId && m.IsAvailable);
            if (movie is null)
                return false;

            movie.IsAvailable = false;
            try
            {
                await _ctx.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task MarkAvailableAsync(int movieId)
        {
            var movie = await _set.SingleOrDefaultAsync(m => m.Id == movieId);
            if (movie is null)
                return;

            movie.IsAvailable = true;
            await _ctx.SaveChangesAsync();
        }
    }
}
