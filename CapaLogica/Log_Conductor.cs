using CapaDatos;
using CapaEntidad;
using System;
using System.Data;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de Lógica de Negocio para la entidad Conductor.
    /// Contiene validaciones específicas antes de llamar a la Capa de Datos.
    /// </summary>
    public class Log_Conductor
    {
        // Singleton
        private static readonly Log_Conductor _instancia = new Log_Conductor();
        public static Log_Conductor Instancia
        {
            get { return Log_Conductor._instancia; }
        }

        // ----------------------------------------------------
        // 1. Método Insertar Conductor (INSERT)
        // ----------------------------------------------------
        public bool InsertarConductor(Conductor conductor)
        {
            // Validación de Lógica de Negocio (BLL)
            if (conductor.DNI.ToString().Length != 8)
            {
                throw new Exception("El DNI del conductor debe tener exactamente 8 dígitos.");
            }
            if (string.IsNullOrWhiteSpace(conductor.NombreConductor))
            {
                throw new Exception("El nombre completo del conductor es obligatorio.");
            }

            // Llama a la Capa de Datos
            return Dat_Conductor.Instancia.InsertarConductor(conductor);
        }

        // ----------------------------------------------------
        // 2. Método Listar Conductores (SELECT)
        // ----------------------------------------------------
        public DataTable ListarConductores()
        {
            // Simplemente pasa la llamada a la Capa de Datos
            return Dat_Conductor.Instancia.ListarConductores();
        }

        // ----------------------------------------------------
        // 3. Método Actualizar Conductor (UPDATE)
        // ----------------------------------------------------
        public bool ActualizarConductor(Conductor conductor)
        {
            // Validación de Lógica de Negocio (BLL)
            if (conductor.DNI.ToString().Length != 8)
            {
                throw new Exception("El DNI del conductor debe tener exactamente 8 dígitos para actualizar.");
            }
            if (string.IsNullOrWhiteSpace(conductor.NombreConductor))
            {
                throw new Exception("El nombre completo del conductor es obligatorio.");
            }
            if (conductor.ConductorID <= 0)
            {
                throw new Exception("Debe seleccionar un conductor válido para actualizar.");
            }

            // Llama a la Capa de Datos
            return Dat_Conductor.Instancia.ActualizarConductor(conductor);
        }

        // ----------------------------------------------------
        // 4. Método Eliminar Conductor (DELETE)
        // ----------------------------------------------------
        public bool EliminarConductor(int idConductor)
        {
            if (idConductor <= 0)
            {
                throw new Exception("El ID del conductor a eliminar no es válido.");
            }
            // Llama a la Capa de Datos. La validación de dependencias la hace el SP.
            return Dat_Conductor.Instancia.EliminarConductor(idConductor);
        }
    }
}