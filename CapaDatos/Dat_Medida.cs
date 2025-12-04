using CapaEntidad;
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace CapaDatos
{
    public class Dat_Medida
    {
        // Singleton
        public static readonly Dat_Medida Instancia = new Dat_Medida();

        // ----------------------------------------------------
        // 1. Método Listar Todas las Medidas (SELECT)
        // ----------------------------------------------------
        public List<Medida> ListarMedidas()
        {
            SqlCommand cmd = null;
            List<Medida> lista = new List<Medida>();

            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("sp_ListarMedidas", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Medida m = new Medida();
                    m.MedidaID = dr.GetInt32(0);
                    m.NombreUnidad = dr.GetString(1);

                    lista.Add(m);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (cmd != null && cmd.Connection != null && cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Close();
                }
            }
            return lista;
        }

        // ----------------------------------------------------
        // 2. Método Insertar Medida (INSERT)
        // ----------------------------------------------------
        public bool InsertarMedida(Medida medida)
        {
            SqlCommand cmd = null;
            bool ok = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("sp_InsertarMedida", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombreunidad", medida.NombreUnidad);

                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0) ok = true;
            }
            catch (SqlException sqlex)
            {
                // Captura errores específicos lanzados por RAISERROR en el SP (Unidad duplicada)
                throw new Exception(sqlex.Message);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (cmd != null && cmd.Connection != null && cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Close();
                }
            }
            return ok;
        }

        // ----------------------------------------------------
        // 3. Método Actualizar Medida (UPDATE)
        // ----------------------------------------------------
        public bool ActualizarMedida(Medida medida)
        {
            SqlCommand cmd = null;
            bool ok = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("sp_ActualizarMedida", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MedidaID", medida.MedidaID);
                cmd.Parameters.AddWithValue("@nombreunidad", medida.NombreUnidad);

                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0) ok = true;
            }
            catch (SqlException sqlex)
            {
                // Captura errores específicos si hubiera validaciones adicionales en el SP
                throw new Exception(sqlex.Message);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (cmd != null && cmd.Connection != null && cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Close();
                }
            }
            return ok;
        }

        // ----------------------------------------------------
        // 4. Método Eliminar Medida (DELETE)
        // ----------------------------------------------------
        public bool EliminarMedida(int idMedida)
        {
            SqlCommand cmd = null;
            bool ok = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("sp_EliminarMedida", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MedidaID", idMedida);

                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0) ok = true;
            }
            catch (SqlException sqlex)
            {
                // Captura errores específicos lanzados por RAISERROR en el SP (Dependencias)
                throw new Exception(sqlex.Message);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (cmd != null && cmd.Connection != null && cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Close();
                }
            }
            return ok;
        }
    }
}