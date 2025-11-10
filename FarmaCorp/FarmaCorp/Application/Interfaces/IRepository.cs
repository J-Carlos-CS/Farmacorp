using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaCorp.Application.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetAsync(object id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
        IQueryable<T> Query();
    }
}
