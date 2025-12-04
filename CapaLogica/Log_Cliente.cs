using CapaDatos;
using CapaEntidad;
using System;
using System.Data;

namespace CapaNegocio
{
    public class Log_Cliente
    {
        // Singleton
        public static readonly Log_Cliente Instancia = new Log_Cliente();

        public DataTable ListarClientes()
        {
            try
            {
                return Dat_Cliente.Instancia.ListarClientes();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int InsertarCliente(Cliente cliente)
        {
            // Validación de negocio
            if (string.IsNullOrWhiteSpace(cliente.CodigoRUC) || string.IsNullOrWhiteSpace(cliente.Empresa))
            {
                throw new ArgumentException("El Código RUC y la Razón Social (Empresa) son obligatorios.");
            }

            try
            {
                return Dat_Cliente.Instancia.InsertarCliente(cliente);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool ActualizarCliente(Cliente cliente)
        {
            if (cliente.ClienteID <= 0)
            {
                throw new ArgumentException("ID de Cliente inválido. No se puede actualizar.");
            }

            if (string.IsNullOrWhiteSpace(cliente.CodigoRUC) || string.IsNullOrWhiteSpace(cliente.Empresa))
            {
                throw new ArgumentException("El Código RUC y la Razón Social son obligatorios para actualizar.");
            }

            try
            {
                return Dat_Cliente.Instancia.ActualizarCliente(cliente);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool EliminarCliente(int clienteID)
        {
            if (clienteID <= 0)
            {
                throw new ArgumentException("ID de Cliente inválido para la eliminación.");
            }

            try
            {
                return Dat_Cliente.Instancia.EliminarCliente(clienteID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
