using DotnetTP.Models;

namespace TP4_Dotnet.Services.Interfaces;

public interface ICustomerService
{
    Task<IReadOnlyList<Customer>> GetAllWithMembershipAsync();
    Task<IReadOnlyList<MembershipType>> GetMembershipTypesAsync();
    Task CreateAsync(Customer customer);
    Task<Customer> CreateForIdentityAsync(string name, string email);
    Task DeleteAsync(int customerId);
}
