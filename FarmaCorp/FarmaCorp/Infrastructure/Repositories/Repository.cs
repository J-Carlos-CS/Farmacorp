using FarmaCorp.Application.Interfaces;
using FarmaCorp.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaCorp.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly FarmacorpDbContext _ctx;
        public Repository(FarmacorpDbContext ctx) { _ctx = ctx; }
        public virtual async Task<T?> GetAsync(object id) => await _ctx.Set<T>().FindAsync(id);
        public virtual async Task AddAsync(T entity) => await _ctx.Set<T>().AddAsync(entity);
        public virtual void Update(T entity) => _ctx.Set<T>().Update(entity);
        public virtual void Remove(T entity) => _ctx.Set<T>().Remove(entity);
        public virtual IQueryable<T> Query() => _ctx.Set<T>().AsQueryable();
    }
}
