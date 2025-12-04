using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Producto
    {
        public int ProductoID { get; set; }
        public int MedidaID { get; set; } // FK
        public string NombreProducto { get; set; }
        public string NombreSecundario { get; set; }
        public string Descripcion { get; set; }
        public int? Stock { get; set; }
        public decimal? Peso { get; set; }
        public DateTime? FechaRegistro { get; set; }
        public string Estado { get; set; }

        // Propiedad de Navegación
        public Medida oMedida { get; set; }
    }
}
