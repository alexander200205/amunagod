using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Conductor
    {
        // Propiedades mapeadas a la tabla Conductor
        public int ConductorID { get; set; }

        // Clave Foránea a Categoria
        public int CategoriaID { get; set; }

        public string NombreConductor { get; set; }
        public int DNI { get; set; } // Lo definimos como NOT NULL, si fuera NULL sería 'int?'
        public string Estado { get; set; }

        // Propiedad de Navegación: Referencia a la entidad padre (Categoria)
        public Categoria oCategoria { get; set; }
    }
}
