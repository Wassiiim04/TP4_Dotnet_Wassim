namespace DotnetTP.ViewModels;

public sealed record MovieListItemVm(string? Name, string? GenreName, bool IsAvailable);

public sealed record MovieCountByGenreVm(int GenreId, string GenreName, int MovieCount);

public sealed record RentalHistoryItemVm(int RentalId, int MovieId, string MovieTitle, DateTime RentedAt);

public sealed record MostRentedMovieVm(string MovieTitle, int RentalCount);
