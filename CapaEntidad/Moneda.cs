using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Moneda
    {
        public int MonedaID { get; set; }
        public DateTime Registro { get; set; }
        public string CodigoISO { get; set; }
        public string NombreMoneda { get; set; }
        public string Simbolo { get; set; }
        public string Pais { get; set; }
        public string Activo { get; set; }
    }
}
