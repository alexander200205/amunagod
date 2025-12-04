using CapaEntidad;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace CapadePresentacion.Forms.Coordinadordetrafico.CrudCliente
{
    public partial class Crudclientes : Form
    {
        private int IDClienteSeleccionado = 0;

        public Crudclientes()
        {
            InitializeComponent();
            CargarUbigeo();
            CargarClientes();
        }

        // ============================================================
        // 1. CARGAR UBIGEO
        // ============================================================
        private void CargarUbigeo()
        {
            try
            {
                List<Ubigeo> lista = Log_Ubigeo.Instancia.ListarUbigeos();

                ubigeotxt.DataSource = lista;
                ubigeotxt.DisplayMember = "NombreUbigeo";
                ubigeotxt.ValueMember = "UbigeoID";
                ubigeotxt.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar ubigeos: " + ex.Message);
            }
        }

        // ============================================================
        // 2. CARGAR CLIENTES
        // ============================================================
        private void CargarClientes()
        {
            try
            {
                DataTable dt = Log_Cliente.Instancia.ListarClientes();
                datagridconductores.DataSource = dt;

                datagridconductores.Columns["ClienteID"].Visible = false;
                datagridconductores.Columns["UbigeoID"].Visible = false;

                datagridconductores.Columns["CodigoRUC"].HeaderText = "RUC";
                datagridconductores.Columns["Empresa"].HeaderText = "Razón Social";
                datagridconductores.Columns["Telefono"].HeaderText = "Teléfono";
                datagridconductores.Columns["Correo"].HeaderText = "Correo";
                datagridconductores.Columns["Direccion"].HeaderText = "Dirección";
                datagridconductores.Columns["Activo"].HeaderText = "Estado";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message);
            }
        }

        // ============================================================
        // 3. LIMPIAR CAMPOS
        // ============================================================
        private void LimpiarCampos()
        {
            IDClienteSeleccionado = 0;

            codigotxt.Text = "";
            empresatxt.Text = "";            // CodigoRUC (RUC)
            nombrecompletotxt.Text = "";    // Empresa (Razón Social)
            telefonotxt.Text = "";
            correotxt.Text = "";            // Campo Correo
            direcciontxt.Text = "";
            ubigeotxt.SelectedIndex = -1;
            txtbuscar.Text = "";

            nombrecompletotxt.Focus();
        }

        // ============================================================
        // 4. AGREGAR CLIENTE
        // ============================================================
        private void Agregar_Click(object sender, EventArgs e)
        {
            if (IDClienteSeleccionado != 0)
            {
                MessageBox.Show("Estás editando. Usa 'Actualizar' o 'Nuevo'.");
                return;
            }

            try
            {
                if (ubigeotxt.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un Ubigeo.");
                    return;
                }

                Cliente c = new Cliente
                {
                    CodigoRUC = empresatxt.Text.Trim(),          // RUC
                    Empresa = nombrecompletotxt.Text.Trim(),    // Razón Social
                    Telefono = telefonotxt.Text.Trim(),
                    Correo = correotxt.Text.Trim(),
                    Direccion = direcciontxt.Text.Trim(),
                    UbigeoID = Convert.ToInt32(ubigeotxt.SelectedValue),
                    Activo = true
                };

                int nuevoID = Log_Cliente.Instancia.InsertarCliente(c);

                if (nuevoID > 0)
                {
                    MessageBox.Show("Cliente registrado correctamente.");
                    LimpiarCampos();
                    CargarClientes();
                }
                else
                {
                    MessageBox.Show("No se pudo registrar el cliente.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar cliente: " + ex.Message);
            }
        }

        // ============================================================
        // 5. ACTUALIZAR CLIENTE
        // ============================================================
        private void Actualizar_Click(object sender, EventArgs e)
        {
            if (IDClienteSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            try
            {
                if (ubigeotxt.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un Ubigeo.");
                    return;
                }

                Cliente c = new Cliente
                {
                    ClienteID = IDClienteSeleccionado,
                    CodigoRUC = empresatxt.Text.Trim(),
                    Empresa = nombrecompletotxt.Text.Trim(),
                    Telefono = telefonotxt.Text.Trim(),
                    Correo = correotxt.Text.Trim(),
                    Direccion = direcciontxt.Text.Trim(),
                    UbigeoID = Convert.ToInt32(ubigeotxt.SelectedValue),
                    Activo = true
                };

                bool ok = Log_Cliente.Instancia.ActualizarCliente(c);

                if (ok)
                {
                    MessageBox.Show("Cliente actualizado.");
                    LimpiarCampos();
                    CargarClientes();
                }
                else
                {
                    MessageBox.Show(" se actualizó el cliente.");
                    LimpiarCampos();
                    CargarClientes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar cliente: " + ex.Message);
            }
        }

        // ============================================================
        // 6. ELIMINAR CLIENTE
        // ============================================================
        private void Eliminar_Click(object sender, EventArgs e)
        {
            if (IDClienteSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            if (MessageBox.Show("¿Eliminar cliente?", "Confirmar", MessageBoxButtons.YesNo)
                == DialogResult.Yes)
            {
                try
                {
                    bool ok = Log_Cliente.Instancia.EliminarCliente(IDClienteSeleccionado);

                    if (ok)
                    {
                        MessageBox.Show("Cliente eliminado.");
                        LimpiarCampos();
                        CargarClientes();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el cliente. Verifique dependencias.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar cliente: " + ex.Message);
                }
            }
        }

        // ============================================================
        // 7. SELECCIONAR EN GRID
        // Carga los datos en los TXTs al hacer click en la fila.
        // ============================================================
        private void datagridconductores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = datagridconductores.Rows[e.RowIndex];

            // 1. Capturar el ID
            IDClienteSeleccionado = Convert.ToInt32(fila.Cells["ClienteID"].Value);

            // 2. Cargar datos en los campos de texto (TXTs)
            codigotxt.Text = IDClienteSeleccionado.ToString();
            empresatxt.Text = fila.Cells["CodigoRUC"].Value.ToString();       // RUC
            nombrecompletotxt.Text = fila.Cells["Empresa"].Value.ToString();  // Razón Social
            telefonotxt.Text = fila.Cells["Telefono"].Value.ToString();
            correotxt.Text = fila.Cells["Correo"].Value.ToString();
            direcciontxt.Text = fila.Cells["Direccion"].Value.ToString();

            // 3. Seleccionar el Ubigeo
            ubigeotxt.SelectedValue = Convert.ToInt32(fila.Cells["UbigeoID"].Value);
        }

        // ============================================================
        // 8. BUSCAR EN TIEMPO REAL
        // ============================================================
        private void txtbuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string filtro = txtbuscar.Text.Trim();
                DataTable dt = (DataTable)datagridconductores.DataSource;

                dt.DefaultView.RowFilter =
                    $"CodigoRUC LIKE '%{filtro}%' OR Empresa LIKE '%{filtro}%'";
            }
            catch { }
        }

        private void nuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void Cerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void correotxt_TextChanged(object sender, EventArgs e)
        {
            // Método vacío.
        }

        private void datagridconductores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Este evento no se usa para cargar datos; el evento correcto es CellClick.
        }

        private void datagridconductores_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow fila = datagridconductores.Rows[e.RowIndex];

                // Capturar el ID del cliente
                IDClienteSeleccionado = Convert.ToInt32(fila.Cells["ClienteID"].Value);

                // Cargar datos del cliente en los TextBox
                codigotxt.Text = IDClienteSeleccionado.ToString();
                empresatxt.Text = Convert.ToString(fila.Cells["CodigoRUC"].Value);
                nombrecompletotxt.Text = Convert.ToString(fila.Cells["Empresa"].Value);
                telefonotxt.Text = Convert.ToString(fila.Cells["Telefono"].Value);
                correotxt.Text = Convert.ToString(fila.Cells["Correo"].Value);
                direcciontxt.Text = Convert.ToString(fila.Cells["Direccion"].Value);

                // Seleccionar Ubigeo
                object ubigeoValue = fila.Cells["UbigeoID"].Value;
                if (ubigeoValue != null && ubigeoValue != DBNull.Value)
                    ubigeotxt.SelectedValue = Convert.ToInt32(ubigeoValue);
                else
                    ubigeotxt.SelectedIndex = -1;

                // ⚡ CARGAR ÓRDENES DEL CLIENTE
                CargarOrdenesDelCliente(IDClienteSeleccionado);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos del cliente: " + ex.Message);
            }
        }


        private void CargarOrdenesDelCliente(int idCliente)
        {
            try
            {
                var dt = Log_OrdenTransporte.Instancia.ListarOrdenesPorCliente(idCliente);
                ordenesdecompragrid.DataSource = dt;

                // Si deseas ocultar columnas puedes hacerlo aquí.
                // ordenesdecompragrid.Columns["ClienteID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar órdenes: " + ex.Message);
            }
        }



        private int clienteSeleccionadoID = 0;

        private void clientesGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                clienteSeleccionadoID = Convert.ToInt32(datagridconductores.Rows[e.RowIndex].Cells["ClienteID"].Value);
            }
        }

        private void ordenesdecompragrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {



        }

        private void Consultar_Click(object sender, EventArgs e)
        {
            if (clienteSeleccionadoID == 0)
            {
                MessageBox.Show("Seleccione un cliente primero.");
                return;
            }

            var lista = Log_OrdenTransporte.Instancia.ListarOrdenesPorCliente(clienteSeleccionadoID);
            ordenesdecompragrid.DataSource = lista;
        }
    }
}