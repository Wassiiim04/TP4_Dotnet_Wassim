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

        public async Task<bool> TryMarkUnavailableAsync(int movieId) =>
            await _set.Where(m => m.Id == movieId && m.IsAvailable)
                .ExecuteUpdateAsync(update => update.SetProperty(m => m.IsAvailable, false)) > 0;

        public async Task MarkAvailableAsync(int movieId) =>
            await _set.Where(m => m.Id == movieId)
                .ExecuteUpdateAsync(update => update.SetProperty(m => m.IsAvailable, true));
    }
}
