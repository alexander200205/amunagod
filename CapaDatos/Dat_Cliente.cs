using CapaEntidad;
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class Dat_Cliente
    {
        public static readonly Dat_Cliente Instancia = new Dat_Cliente();

        public DataTable ListarClientes()
        {
            SqlCommand cmd = null;
            DataTable dt = new DataTable();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("SP_ListarClientes", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener la lista de clientes.", ex);
            }
            finally
            {
                if (cmd != null && cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Close();
                }
            }
            return dt;
        }

        public int InsertarCliente(Cliente cliente)
        {
            SqlCommand cmd = null;
            int idGenerado = 0;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("SP_InsertarCliente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CodigoRUC", cliente.CodigoRUC);
                cmd.Parameters.AddWithValue("@Empresa", cliente.Empresa);
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(cliente.Telefono) ? (object)DBNull.Value : cliente.Telefono);
                cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(cliente.Correo) ? (object)DBNull.Value : cliente.Correo);
                cmd.Parameters.AddWithValue("@Direccion", string.IsNullOrWhiteSpace(cliente.Direccion) ? (object)DBNull.Value : cliente.Direccion);
                cmd.Parameters.AddWithValue("@UbigeoID", cliente.UbigeoID.HasValue ? (object)cliente.UbigeoID.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Activo", cliente.Activo.HasValue ? (object)cliente.Activo.Value : (object)DBNull.Value);

                cn.Open();
                object obj = cmd.ExecuteScalar();
                if (obj != null && obj != DBNull.Value)
                {
                    idGenerado = Convert.ToInt32(obj);
                }
            }
            catch (SqlException sqlex)
            {
                throw new Exception(sqlex.Message);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (cmd != null && cmd.Connection.State == ConnectionState.Open) cmd.Connection.Close();
            }
            return idGenerado;
        }

        public bool ActualizarCliente(Cliente cliente)
        {
            SqlCommand cmd = null;
            bool ok = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("SP_ActualizarCliente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ClienteID", cliente.ClienteID);
                cmd.Parameters.AddWithValue("@CodigoRUC", cliente.CodigoRUC);
                cmd.Parameters.AddWithValue("@Empresa", cliente.Empresa);
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(cliente.Telefono) ? (object)DBNull.Value : cliente.Telefono);
                cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(cliente.Correo) ? (object)DBNull.Value : cliente.Correo);
                cmd.Parameters.AddWithValue("@Direccion", string.IsNullOrWhiteSpace(cliente.Direccion) ? (object)DBNull.Value : cliente.Direccion);
                cmd.Parameters.AddWithValue("@UbigeoID", cliente.UbigeoID.HasValue ? (object)cliente.UbigeoID.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Activo", cliente.Activo.HasValue ? (object)cliente.Activo.Value : (object)DBNull.Value);

                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0) ok = true;
            }
            catch (SqlException sqlex)
            {
                throw new Exception(sqlex.Message);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (cmd != null && cmd.Connection.State == ConnectionState.Open) cmd.Connection.Close();
            }
            return ok;
        }

        public bool EliminarCliente(int clienteID)
        {
            SqlCommand cmd = null;
            bool ok = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("SP_EliminarCliente", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ClienteID", clienteID);
                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0) ok = true;
            }
            catch (SqlException sqlex)
            {
                throw new Exception(sqlex.Message);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (cmd != null && cmd.Connection.State == ConnectionState.Open) cmd.Connection.Close();
            }
            return ok;
        }
    }
}
