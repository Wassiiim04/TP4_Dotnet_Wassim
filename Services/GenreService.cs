using DotnetTP.Models;
using TP4_Dotnet.Repositories;
using TP4_Dotnet.Services.Interfaces;

namespace DotnetTP.Services;

public sealed class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre> _genres;
    private readonly IUnitOfWork _unitOfWork;

    public GenreService(IGenericRepository<Genre> genres, IUnitOfWork unitOfWork)
        => (_genres, _unitOfWork) = (genres, unitOfWork);

    public Task<IReadOnlyList<Genre>> GetAllAsync() => _genres.GetAllAsync();

    public async Task CreateAsync(Genre genre)
    {
        await _genres.AddAsync(genre);
        await _unitOfWork.SaveCatalogAsync();
    }
}
