using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaCorp.Domain.Entities
{
    public class TiposProducto
    {
        public int IdTipoProducto { get; set; }
        public string Descripcion { get; set; } = null!;
        public ICollection<ExpProducto>? ExpProductos { get; set; }
    }
}
