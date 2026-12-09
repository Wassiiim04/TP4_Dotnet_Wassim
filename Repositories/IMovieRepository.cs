using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetTP.Models;

namespace TP4_Dotnet.Repositories
{
    public interface IMovieRepository : IGenericRepository<Movie>
    {
        Task<IReadOnlyList<Movie>> GetByGenreAsync(int genreId);
        Task<IReadOnlyList<Movie>> GetAvailableAsync();
        Task<bool> TryMarkUnavailableAsync(int movieId);
        Task MarkAvailableAsync(int movieId);
    }
}
