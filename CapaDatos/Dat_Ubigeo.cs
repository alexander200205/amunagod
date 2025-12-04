using CapaEntidad;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class Dat_Ubigeo
    {
        public static readonly Dat_Ubigeo Instancia = new Dat_Ubigeo();

        public List<Ubigeo> ListarUbigeos()
        {
            List<Ubigeo> lista = new List<Ubigeo>();
            SqlCommand cmd = null;
            SqlDataReader dr = null;

            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("SP_ListarUbigeos", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cn.Open();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Ubigeo u = new Ubigeo
                    {
                        UbigeoID = Convert.ToInt32(dr["UbigeoID"]),
                        CodigoRENIEC = dr["CodigoRENIEC"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["CodigoRENIEC"]),
                        Departamento = dr["Departamento"].ToString(),
                        Provincia = dr["Provincia"].ToString(),
                        Distrito = dr["Distrito"].ToString(),
                        Altitud = dr["Altitud"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(dr["Altitud"]),
                        Latitud = dr["Latitud"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(dr["Latitud"]),
                        Longitud = dr["Longitud"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(dr["Longitud"])
                    };
                    lista.Add(u);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar Ubigeos en CapaDatos.", ex);
            }
            finally
            {
                if (dr != null) dr.Close();
                if (cmd != null && cmd.Connection.State == System.Data.ConnectionState.Open) cmd.Connection.Close();
            }
            return lista;
        }

        public int InsertarUbigeo(Ubigeo ubigeo)
        {
            SqlCommand cmd = null;
            int idGenerado = 0;

            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("SP_InsertarUbigeo", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CodigoRENIEC", ubigeo.CodigoRENIEC.HasValue ? (object)ubigeo.CodigoRENIEC.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Departamento", ubigeo.Departamento);
                cmd.Parameters.AddWithValue("@Provincia", ubigeo.Provincia);
                cmd.Parameters.AddWithValue("@Distrito", ubigeo.Distrito);
                cmd.Parameters.AddWithValue("@Altitud", ubigeo.Altitud.HasValue ? (object)ubigeo.Altitud.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Latitud", ubigeo.Latitud.HasValue ? (object)ubigeo.Latitud.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Longitud", ubigeo.Longitud.HasValue ? (object)ubigeo.Longitud.Value : DBNull.Value);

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
                if (cmd != null && cmd.Connection.State == System.Data.ConnectionState.Open) cmd.Connection.Close();
            }
            return idGenerado;
        }

        public bool ActualizarUbigeo(Ubigeo ubigeo)
        {
            SqlCommand cmd = null;
            bool resultado = false;

            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("SP_ActualizarUbigeo", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UbigeoID", ubigeo.UbigeoID);
                cmd.Parameters.AddWithValue("@CodigoRENIEC", ubigeo.CodigoRENIEC.HasValue ? (object)ubigeo.CodigoRENIEC.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Departamento", ubigeo.Departamento);
                cmd.Parameters.AddWithValue("@Provincia", ubigeo.Provincia);
                cmd.Parameters.AddWithValue("@Distrito", ubigeo.Distrito);
                cmd.Parameters.AddWithValue("@Altitud", ubigeo.Altitud.HasValue ? (object)ubigeo.Altitud.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Latitud", ubigeo.Latitud.HasValue ? (object)ubigeo.Latitud.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Longitud", ubigeo.Longitud.HasValue ? (object)ubigeo.Longitud.Value : DBNull.Value);

                cn.Open();
                int filasAfectadas = cmd.ExecuteNonQuery();
                resultado = filasAfectadas > 0;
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
                if (cmd != null && cmd.Connection.State == System.Data.ConnectionState.Open) cmd.Connection.Close();
            }
            return resultado;
        }

        public bool EliminarUbigeo(int ubigeoID)
        {
            SqlCommand cmd = null;
            bool resultado = false;

            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("SP_EliminarUbigeo", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UbigeoID", ubigeoID);

                cn.Open();
                int filasAfectadas = cmd.ExecuteNonQuery();
                resultado = filasAfectadas > 0;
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
                if (cmd != null && cmd.Connection.State == System.Data.ConnectionState.Open) cmd.Connection.Close();
            }
            return resultado;
        }
    }
}
