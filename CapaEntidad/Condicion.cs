using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Condicion
    {
        public int CondicionID { get; set; }
        public DateTime Registro { get; set; }
        public string CondicionNombre { get; set; }
        public int? Dias { get; set; }
        public bool Activo { get; set; }
    }
}
