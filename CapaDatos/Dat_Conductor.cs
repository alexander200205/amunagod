using CapaEntidad;
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace CapaDatos
{
    public class Dat_Conductor
    {
        // Singleton
        public static readonly Dat_Conductor Instancia = new Dat_Conductor();

        // ----------------------------------------------------
        // 1. Método Insertar Nuevo Conductor (INSERT)
        // ----------------------------------------------------
        public bool InsertarConductor(Conductor conductor)
        {
            SqlCommand cmd = null;
            bool ok = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("sp_InsertarConductor", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                // Mapeo de Parámetros
                cmd.Parameters.AddWithValue("@CategoriaID", conductor.CategoriaID);
                cmd.Parameters.AddWithValue("@nombre_conductor", conductor.NombreConductor);
                cmd.Parameters.AddWithValue("@DNI", conductor.DNI);
                cmd.Parameters.AddWithValue("@estado", conductor.Estado);

                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0) ok = true;
            }
            catch (SqlException sqlex)
            {
                // Captura errores específicos lanzados por RAISERROR en el SP (DNI duplicado, FK, etc.)
                throw new Exception(sqlex.Message);
            }
            catch (Exception)
            {
                throw; // Otros errores (ej. de conexión, formato)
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
        // 2. Método Listar Conductores (SELECT)
        // ----------------------------------------------------
        public DataTable ListarConductores()
        {
            SqlCommand cmd = null;
            DataTable dt = new DataTable();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("sp_ListarConductor", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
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
            return dt;
        }

        // ----------------------------------------------------
        // 3. Método Actualizar Conductor (UPDATE)
        // ----------------------------------------------------
        public bool ActualizarConductor(Conductor conductor)
        {
            SqlCommand cmd = null;
            bool ok = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("sp_ActualizarConductor", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                // Parámetros para la actualización
                cmd.Parameters.AddWithValue("@ConductorID", conductor.ConductorID);
                cmd.Parameters.AddWithValue("@CategoriaID", conductor.CategoriaID);
                cmd.Parameters.AddWithValue("@nombre_conductor", conductor.NombreConductor);
                cmd.Parameters.AddWithValue("@DNI", conductor.DNI);
                cmd.Parameters.AddWithValue("@estado", conductor.Estado);

                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0) ok = true;
            }
            catch (SqlException sqlex)
            {
                // Captura errores específicos lanzados por RAISERROR en el SP (DNI duplicado, FK, etc.)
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
        // 4. Método Eliminar Conductor (DELETE)
        // ----------------------------------------------------
        public bool EliminarConductor(int idConductor)
        {
            SqlCommand cmd = null;
            bool ok = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("sp_EliminarConductor", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ConductorID", idConductor);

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