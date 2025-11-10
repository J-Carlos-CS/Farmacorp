using FarmaCorp.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaCorp.Infrastructure.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IProductoRepository Productos { get; }
        Task<int> SaveChangesAsync();
        Task<Dictionary<string, object?>> ExecuteStoredProcedureAsync(string procName, Dictionary<string, object?> parameters);
    }
}
