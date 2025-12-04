using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Guiatransporte
    {
        public int GuiatransporteID { get; set; }
        public int ConductorID { get; set; } // FK
        public int OrdenTransporteID { get; set; } // FK
        public int ProductoID { get; set; } // FK

        // Propiedades de Navegación
        public Conductor oConductor { get; set; }
        public OrdenTransporte oOrdenTransporte { get; set; }
        public Producto oProducto { get; set; }
    }
}
