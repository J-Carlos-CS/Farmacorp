using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaCorp.Domain.Entities
{
    public class CodigoBarra
    {
        public int IdCodigoBarra { get; set; }
        public string UniqueCodigo { get; set; } = null!;
        public int IdProducto { get; set; }
        public ProductoERP? Producto { get; set; }
    }
}
