using DotnetTP.Models;

namespace TP4_Dotnet.Services.Interfaces;

public interface IGenreService
{
    Task<IReadOnlyList<Genre>> GetAllAsync();
    Task CreateAsync(Genre genre);
}
