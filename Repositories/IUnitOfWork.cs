using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetTP;

namespace TP4_Dotnet.Repositories
{
    public interface IUnitOfWork
    {
        Task<int> SaveCatalogAsync();
        Task<int> SaveRentalAsync();
    }

    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _catalog;
        private readonly RentalDbContext _rental;
        public UnitOfWork(ApplicationDbContext catalog, RentalDbContext rental) => (_catalog, _rental) = (catalog, rental);

        public Task<int> SaveCatalogAsync() => _catalog.SaveChangesAsync();
        public Task<int> SaveRentalAsync() => _rental.SaveChangesAsync();
    }
}