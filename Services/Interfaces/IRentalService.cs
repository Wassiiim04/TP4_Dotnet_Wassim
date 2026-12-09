using DotnetTP.ViewModels;

namespace TP4_Dotnet.Services.Interfaces;

public interface IRentalService
{
    Task<IReadOnlyList<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId);
}
