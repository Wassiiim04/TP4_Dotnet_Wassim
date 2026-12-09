using DotnetTP.Models;
using Microsoft.EntityFrameworkCore;
using TP4_Dotnet.Repositories;
using TP4_Dotnet.Services.Interfaces;

namespace DotnetTP.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly IGenericRepository<Customer> _customers;
    private readonly IGenericRepository<MembershipType> _membershipTypes;
    private readonly IUnitOfWork _unitOfWork;

    public CustomerService(
        IGenericRepository<Customer> customers,
        IGenericRepository<MembershipType> membershipTypes,
        IUnitOfWork unitOfWork)
        => (_customers, _membershipTypes, _unitOfWork) = (customers, membershipTypes, unitOfWork);

    public async Task<IReadOnlyList<Customer>> GetAllWithMembershipAsync() =>
        await _customers.Query().AsNoTracking()
            .Include(customer => customer.MembershipType)
            .OrderBy(customer => customer.Name)
            .ToListAsync();

    public Task<IReadOnlyList<MembershipType>> GetMembershipTypesAsync() =>
        _membershipTypes.GetAllAsync();

    public async Task CreateAsync(Customer customer)
    {
        await _customers.AddAsync(customer);
        await _unitOfWork.SaveRentalAsync();
    }
}
