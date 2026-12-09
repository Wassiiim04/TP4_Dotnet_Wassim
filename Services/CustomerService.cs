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

    public async Task<Customer> CreateForIdentityAsync(string name, string email)
    {
        var standardMembership = await _membershipTypes.Query().AsNoTracking()
            .Where(type => type.Name == "Standard")
            .Select(type => (int?)type.Id)
            .FirstOrDefaultAsync();
        var membershipTypeId = standardMembership
            ?? await _membershipTypes.Query().AsNoTracking()
                .OrderBy(type => type.Id)
                .Select(type => type.Id)
                .FirstAsync();

        var customer = new Customer
        {
            Name = name,
            Email = email,
            MembershipTypeId = membershipTypeId
        };

        await _customers.AddAsync(customer);
        await _unitOfWork.SaveRentalAsync();
        return customer;
    }

    public async Task DeleteAsync(int customerId)
    {
        var customer = await _customers.GetByIdAsync(customerId);
        if (customer is null)
            return;

        _customers.Remove(customer);
        await _unitOfWork.SaveRentalAsync();
    }
}
