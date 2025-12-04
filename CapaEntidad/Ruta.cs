using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Ruta
    {
        public int RutaID { get; set; }
        public DateTime Registro { get; set; }
        public string Nombre { get; set; }
        public string Origen { get; set; }
        public string Destino { get; set; }
        public decimal? Distancia { get; set; }
        public bool Activo { get; set; }
    }
}
