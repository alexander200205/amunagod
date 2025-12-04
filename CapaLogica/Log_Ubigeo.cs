using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;

namespace CapaNegocio
{
    public class Log_Ubigeo
    {
        // Singleton
        public static readonly Log_Ubigeo Instancia = new Log_Ubigeo();

        public List<Ubigeo> ListarUbigeos()
        {
            try
            {
                return Dat_Ubigeo.Instancia.ListarUbigeos();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int InsertarUbigeo(Ubigeo ubigeo)
        {
            if (string.IsNullOrWhiteSpace(ubigeo.Departamento) ||
                string.IsNullOrWhiteSpace(ubigeo.Provincia) ||
                string.IsNullOrWhiteSpace(ubigeo.Distrito))
            {
                throw new ArgumentException("Departamento, Provincia y Distrito son obligatorios.");
            }

            try
            {
                return Dat_Ubigeo.Instancia.InsertarUbigeo(ubigeo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool ActualizarUbigeo(Ubigeo ubigeo)
        {
            if (ubigeo.UbigeoID <= 0)
            {
                throw new ArgumentException("ID de Ubigeo inválido para la actualización.");
            }

            if (string.IsNullOrWhiteSpace(ubigeo.Departamento) ||
                string.IsNullOrWhiteSpace(ubigeo.Provincia) ||
                string.IsNullOrWhiteSpace(ubigeo.Distrito))
            {
                throw new ArgumentException("Departamento, Provincia y Distrito son obligatorios.");
            }

            try
            {
                return Dat_Ubigeo.Instancia.ActualizarUbigeo(ubigeo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool EliminarUbigeo(int ubigeoID)
        {
            if (ubigeoID <= 0)
            {
                throw new ArgumentException("ID de Ubigeo inválido para la eliminación.");
            }

            try
            {
                return Dat_Ubigeo.Instancia.EliminarUbigeo(ubigeoID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
