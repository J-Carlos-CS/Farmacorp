using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaCorp.Domain.Entities
{
    public class ExpProducto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = null!;
        public decimal? Precio { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime? FechaVencimiento { get; set; }
        public string? Observaciones { get; set; }
        public int? IdTipoProducto { get; set; }
        public TiposProducto? TipoProducto { get; set; }
        public ProductoERP? ProductoERP { get; set; }
        public ICollection<ProductosCategorias>? ProductosCategorias { get; set; }
    }
}
