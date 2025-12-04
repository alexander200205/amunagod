using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Cliente
    {
        public int ClienteID { get; set; }
        public string CodigoRUC { get; set; }
        public string Empresa { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }
        public int? UbigeoID { get; set; } // FK (nullable)
        public bool? Activo { get; set; }

        // Propiedad de Navegación
        public Ubigeo oUbigeo { get; set; }
    }
}
