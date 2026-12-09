using DotnetTP.ViewModels;

namespace TP4_Dotnet.Services.Interfaces;

public interface IRentalService
{
    Task<IReadOnlyList<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId);
    Task<RentalHistoryItemVm?> GetRentalDetailsAsync(int rentalId, int customerId);
    Task<(bool Success, string Message)> RentMovie(int movieId, int customerId);
}
