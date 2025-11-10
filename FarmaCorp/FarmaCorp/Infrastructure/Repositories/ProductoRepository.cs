using FarmaCorp.Application.Interfaces;
using FarmaCorp.Domain.Entities;
using FarmaCorp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaCorp.Infrastructure.Repositories
{
    public class ProductoRepository : Repository<ProductoERP>, IProductoRepository
    {
        public ProductoRepository(FarmacorpDbContext ctx) : base(ctx) { }
        public async Task<ProductoERP?> GetWithExpAsync(int id) =>
            await _ctx.Productos.Include(p => p.ExpProducto).FirstOrDefaultAsync(p => p.IdProducto == id);
        public async Task<ProductoERP?> GetByUniqueCodigoAsync(string uniqueCodigo) =>
            await _ctx.Productos.FirstOrDefaultAsync(p => p.UniqueCodigo == uniqueCodigo);
    }
}
