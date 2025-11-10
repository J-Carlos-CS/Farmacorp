using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaCorp.Domain.Entities
{
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Descripcion { get; set; } = null!;
        public bool Activo { get; set; } = true;
        public int? IdCategoriaPadre { get; set; }
        public Categoria? CategoriaPadre { get; set; }
        public ICollection<ProductosCategorias>? ProductosCategorias { get; set; }
    }
}
