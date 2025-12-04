using CapaDatos;
using CapaEntidad;
using System.Collections.Generic;
using System;

namespace CapaNegocio // Aseguramos que usa el mismo namespace que Log_Conductor
{
    /// <summary>
    /// Clase de Lógica de Negocio para la entidad Medida (Unidad).
    /// Contiene validaciones específicas antes de llamar a la Capa de Datos.
    /// </summary>
    public class Log_Medida
    {
        // Singleton
        private static readonly Log_Medida _instancia = new Log_Medida();
        public static Log_Medida Instancia
        {
            get { return Log_Medida._instancia; }
        }

        // ----------------------------------------------------
        // 1. Método Listar Medidas (SELECT)
        // ----------------------------------------------------
        public List<Medida> ListarMedidas()
        {
            return Dat_Medida.Instancia.ListarMedidas();
        }

        // ----------------------------------------------------
        // 2. Método Insertar Medida (INSERT)
        // ----------------------------------------------------
        public bool InsertarMedida(Medida medida)
        {
            // Validación de Lógica de Negocio (BLL):
            if (string.IsNullOrWhiteSpace(medida.NombreUnidad))
            {
                throw new Exception("El nombre de la unidad de medida no puede estar vacío.");
            }

            return Dat_Medida.Instancia.InsertarMedida(medida);
        }

        // ----------------------------------------------------
        // 3. Método Actualizar Medida (UPDATE)
        // ----------------------------------------------------
        public bool ActualizarMedida(Medida medida)
        {
            // Validación de Lógica de Negocio (BLL):
            if (medida.MedidaID <= 0)
            {
                throw new Exception("Debe proporcionar un ID de medida válido para actualizar.");
            }
            if (string.IsNullOrWhiteSpace(medida.NombreUnidad))
            {
                throw new Exception("El nombre de la unidad de medida no puede estar vacío.");
            }

            return Dat_Medida.Instancia.ActualizarMedida(medida);
        }

        // ----------------------------------------------------
        // 4. Método Eliminar Medida (DELETE)
        // ----------------------------------------------------
        public bool EliminarMedida(int idMedida)
        {
            if (idMedida <= 0)
            {
                throw new Exception("El ID de la unidad de medida a eliminar no es válido.");
            }
            // Llama a la Capa de Datos.
            return Dat_Medida.Instancia.EliminarMedida(idMedida);
        }
    }
}