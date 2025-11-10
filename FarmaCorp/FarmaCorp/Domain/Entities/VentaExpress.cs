using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaCorp.Domain.Entities
{
    public class VentaExpress
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string? Cliente { get; set; }
        public int IdProducto { get; set; }
        public string UniqueCodigo { get; set; } = null!;
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }
    }
}
