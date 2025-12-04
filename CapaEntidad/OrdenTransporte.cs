using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class OrdenTransporte
    {
        public int OrdenTransporteID { get; set; }
        public DateTime Registro { get; set; }
        public int ClienteID { get; set; } // FK
        public int VehiculoID { get; set; } // FK
        public int RutaID { get; set; } // FK
        public string Descripcion { get; set; }
        public int CondicionID { get; set; } // FK
        public int MonedaID { get; set; } // FK
        public decimal Flete { get; set; }
        public decimal Retorno { get; set; }
        public string Observaciones { get; set; }
        public bool Activo { get; set; }

        // Propiedades de Navegación
        public Cliente oCliente { get; set; }
        public Vehiculo oVehiculo { get; set; }
        public Ruta oRuta { get; set; }
        public Condicion oCondicion { get; set; }
        public Moneda oMoneda { get; set; }
    }
}
