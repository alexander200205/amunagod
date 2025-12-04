using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class Conexion
    {
        // Patron de Diseño Singleton
        private static readonly Conexion _instancia = new Conexion();
        public static Conexion Instancia
        {
            get { return Conexion._instancia; }
        }

        public SqlConnection Conectar()
        {
            SqlConnection cn = new SqlConnection();

            // Cadena de Conexión Corregida para aceptar el certificado del servidor (TrustServerCertificate=True)
            cn.ConnectionString = "Data Source=LAPTOP-JOIEBC28\\SQLEXPRESS; " +
                                  "Initial Catalog=anumasac; " +
                                  "Integrated Security=true; " +
                                  "TrustServerCertificate=True"; // ¡ESTO RESUELVE EL ERROR SSL!

            return cn;
        }
    }
}