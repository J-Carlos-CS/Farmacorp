using FarmaCorp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaCorp.Application.Interfaces
{
    public interface IProductoRepository : IRepository<ProductoERP>
    {
        Task<ProductoERP?> GetWithExpAsync(int id);
        Task<ProductoERP?> GetByUniqueCodigoAsync(string uniqueCodigo);
    }
}
