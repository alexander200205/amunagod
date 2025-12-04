using CapaDatos; // Necesitas la referencia a Dat_OrdenTransporte
using System;
using System.Data; // Necesitas DataTable
using System.Collections.Generic;
using CapaEntidad; // Necesitas las entidades

namespace CapaNegocio
{
    public class Log_OrdenTransporte
    {
        // Patron Singleton para asegurar una única instancia
        public static readonly Log_OrdenTransporte Instancia = new Log_OrdenTransporte();

        // Constructor privado
        private Log_OrdenTransporte() { }

        // ============================================================
        // 1. LISTAR ÓRDENES FILTRADAS POR CLIENTE
        // Recibe el ClienteID de la presentación y llama a la capa de datos.
        // ============================================================
        public DataTable ListarOrdenesPorCliente(int clienteID)
        {
            // --- Reglas de Negocio / Validaciones ---
            if (clienteID <= 0)
            {
                // Si el ID es inválido, no consultamos la DB y lanzamos un error.
                throw new ArgumentException("El ID del cliente para el filtro no es válido.");
            }

            try
            {
                // Llamada directa a la Capa de Datos
                return Dat_OrdenTransporte.Instancia.ListarOrdenesPorCliente(clienteID);
            }
            catch (Exception ex)
            {
                // Propaga la excepción (ej: error de SQL) a la Capa de Presentación
                throw new Exception("Error en la Capa Lógica al obtener órdenes por cliente.", ex);
            }
        }

        // ============================================================
        // 2. OTROS MÉTODOS (Plantillas)
        // ============================================================

        // Ejemplo de método para listar todas las órdenes (opcional)
        /*
        public DataTable ListarTodasOrdenes()
        {
            try
            {
                return Dat_OrdenTransporte.Instancia.ListarTodasOrdenes();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        */

        // Ejemplo de método para insertar una orden (opcional)
        /*
        public int InsertarOrden(OrdenTransporte orden)
        {
            // Aquí irían las validaciones de negocio (ej: flete no puede ser cero)
            if (orden.Flete <= 0)
            {
                throw new ArgumentException("El valor del Flete debe ser mayor a cero.");
            }
            
            try
            {
                return Dat_OrdenTransporte.Instancia.InsertarOrden(orden);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        */
    }
}