using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace TP4_Dotnet.Repositories
{
    public class GenericRepository<T, TContext> : IGenericRepository<T>
        where T : class where TContext : DbContext
    {
        protected readonly TContext _ctx;
        protected readonly DbSet<T> _set;

        public GenericRepository(TContext ctx) { _ctx = ctx; _set = ctx.Set<T>(); }

        public async Task<IReadOnlyList<T>> GetAllAsync() => await _set.AsNoTracking().ToListAsync();
        public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);
        public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> p) => await _set.AsNoTracking().Where(p).ToListAsync();
        public async Task AddAsync(T e) => await _set.AddAsync(e);
        public void Update(T e) => _set.Update(e);
        public void Remove(T e) => _set.Remove(e);
        public IQueryable<T> Query() => _set.AsQueryable();
    }
}