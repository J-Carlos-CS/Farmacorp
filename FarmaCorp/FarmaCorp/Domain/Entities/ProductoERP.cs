using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaCorp.Domain.Entities
{
    public class ProductoERP
    {
        public int IdProducto { get; set; } // shared PK with ExpProducto
        public decimal Costo { get; set; }
        public string UniqueCodigo { get; set; } = null!;
        public bool Refrescar { get; set; }
        public int Stock { get; set; }
        public ExpProducto? ExpProducto { get; set; }
        public ICollection<CodigoBarra>? CodigosBarras { get; set; }
    }
}
