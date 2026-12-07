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
    }
}