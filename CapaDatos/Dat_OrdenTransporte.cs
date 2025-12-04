using System;
using System.Data;
using Microsoft.Data.SqlClient; // Usando Microsoft.Data.SqlClient para consistencia

namespace CapaDatos
{
    public class Dat_OrdenTransporte
    {
        // Patron Singleton
        public static readonly Dat_OrdenTransporte Instancia = new Dat_OrdenTransporte();

        // Constructor privado para el Singleton
        private Dat_OrdenTransporte() { }

        // ============================================================
        // Método: Listar Ordenes por Cliente ID
        // ============================================================
        public DataTable ListarOrdenesPorCliente(int clienteID)
        {
            SqlCommand cmd = null;
            DataTable dt = new DataTable();
            SqlConnection cn = null;

            try
            {
                // Usando tu método de conexión
                cn = Conexion.Instancia.Conectar();

                // Llamada al Procedimiento Almacenado
                cmd = new SqlCommand("SP_ListarOrdenesPorCliente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                // 1. Agregar el parámetro de entrada para el filtrado
                cmd.Parameters.AddWithValue("@ClienteID", clienteID);

                cn.Open();

                // 2. Ejecutar y llenar el DataTable
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (SqlException sqlex)
            {
                throw new Exception("Error SQL al obtener órdenes por cliente. Detalle: " + sqlex.Message, sqlex);
            }
            catch (Exception ex)
            {
                // Manejo de errores generales
                throw new Exception("Error general en Dat_OrdenTransporte. Detalle: " + ex.Message, ex);
            }
            finally
            {
                // Asegurar que la conexión se cierre
                if (cmd != null && cmd.Connection != null && cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Close();
                }
            }
            return dt;
        }

        // ... Aquí puedes agregar otros métodos CRUD para OrdenTransporte ...
    }
}