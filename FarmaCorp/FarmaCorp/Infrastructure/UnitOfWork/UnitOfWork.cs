using FarmaCorp.Application.Interfaces;
using FarmaCorp.Infrastructure.Data;
using FarmaCorp.Infrastructure.Helpers;
using FarmaCorp.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaCorp.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly FarmacorpDbContext _ctx;
        public IProductoRepository Productos { get; }
        public UnitOfWork(FarmacorpDbContext ctx)
        {
            _ctx = ctx;
            Productos = new ProductoRepository(_ctx);
        }
        public async Task<int> SaveChangesAsync() => await _ctx.SaveChangesAsync();
        public void Dispose() => _ctx.Dispose();

        public async Task<Dictionary<string, object?>> ExecuteStoredProcedureAsync(string procName, Dictionary<string, object?> parameters)
        {
            return await StoredProcHelper.ExecuteStoredProcedureAsync(_ctx.Database.GetDbConnection(), procName, parameters);
        }
    }
}
