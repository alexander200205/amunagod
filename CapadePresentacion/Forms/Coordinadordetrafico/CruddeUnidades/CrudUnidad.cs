using CapaEntidad;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq; // Necesario para consultas LINQ para la búsqueda
using System.Windows.Forms;

namespace CapadePresentacion.Forms.Coordinadordetrafico.CrudUnidad
{
    public partial class CrudUnidad : Form
    {
        // Variable para almacenar el ID de la Medida actualmente seleccionado/editado
        private int IDMedidaSeleccionada = 0;

        // Variable para almacenar la lista original y completa de medidas (Necesaria para filtrar)
        private List<Medida> ListaOriginalMedidas;

        public CrudUnidad()
        {
            InitializeComponent();
            // Carga inicial de datos al abrir el formulario
            CargarMedidas();
        }

        // ------------------------------------------------------------------
        // ## 1. Lógica Auxiliar y Carga Inicial
        // ------------------------------------------------------------------

        private void CargarMedidas()
        {
            try
            {
                // Llama al método ListarMedidas de la Capa de Lógica
                List<Medida> lista = Log_Medida.Instancia.ListarMedidas();

                // Almacena la lista original para usarla en la función de búsqueda/filtro
                ListaOriginalMedidas = lista;

                // Asigna la lista al DataGridView
                unidadesgrid.DataSource = ListaOriginalMedidas;

                // Opcional: Ajustar visualización de columnas
                unidadesgrid.Columns["MedidaID"].Visible = false;
                unidadesgrid.Columns["NombreUnidad"].HeaderText = "Nombre de la Unidad";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar unidades de medida: " + ex.Message, "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            // Reinicia la variable de control
            IDMedidaSeleccionada = 0;

            // Limpia los TextBoxes
            textcodigo.Text = "";
            nombrecompletotxt.Text = "";

            // Enfoca el campo de entrada
            nombrecompletotxt.Focus();
        }

        // ------------------------------------------------------------------
        // ## 2. Implementación de CRUD (Create, Read, Update, Delete)
        // ------------------------------------------------------------------

        private void Consultar_Click(object sender, EventArgs e)
        {
            CargarMedidas();
            MessageBox.Show("Unidades de medida actualizadas.", "Consulta", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Agregar_Click(object sender, EventArgs e)
        {
            // Lógica para AGREGAR nuevo registro (CREATE)
            if (IDMedidaSeleccionada != 0)
            {
                MessageBox.Show("Estás en modo Edición. Usa 'Actualizar' o 'Nuevo'.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Medida nuevaMedida = new Medida();
            try
            {
                // VALIDACIÓN BÁSICA DE CAMPOS
                if (string.IsNullOrWhiteSpace(nombrecompletotxt.Text))
                {
                    throw new Exception("El nombre de la unidad de medida es obligatorio.");
                }

                // Asignar valor desde el TextBox.
                nuevaMedida.NombreUnidad = nombrecompletotxt.Text.Trim();

                // 1. Llamar a la Capa de Negocio para INSERTAR
                bool resultado = Log_Medida.Instancia.InsertarMedida(nuevaMedida);

                if (resultado)
                {
                    MessageBox.Show("Unidad de medida registrada exitosamente.", "Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarMedidas();
                }
            }
            catch (Exception ex)
            {
                // Muestra errores de validación (BLL) o base de datos (DAL)
                MessageBox.Show("Error al registrar unidad: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Actualizar_Click(object sender, EventArgs e)
        {
            // Lógica para ACTUALIZAR registro existente (UPDATE)
            if (IDMedidaSeleccionada == 0)
            {
                MessageBox.Show("Debe seleccionar una unidad de medida de la lista para actualizar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Medida medidaModificada = new Medida();

            try
            {
                medidaModificada.MedidaID = IDMedidaSeleccionada;

                // VALIDACIÓN BÁSICA DE CAMPOS
                if (string.IsNullOrWhiteSpace(nombrecompletotxt.Text))
                {
                    throw new Exception("El nombre de la unidad de medida es obligatorio.");
                }

                // Asignar el nuevo valor
                medidaModificada.NombreUnidad = nombrecompletotxt.Text.Trim();

                // 1. Llamar a la Capa de Negocio para actualizar
                bool resultado = Log_Medida.Instancia.ActualizarMedida(medidaModificada);

                if (resultado)
                {
                    MessageBox.Show("Unidad de medida actualizada exitosamente.", "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarMedidas();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar unidad: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void botoneditar_Click(object sender, EventArgs e)
        {
            // Este método, asociado al botón 'Editar', ejecuta la lógica de 'Eliminar'. (DELETE)

            if (IDMedidaSeleccionada == 0)
            {
                MessageBox.Show("Debe seleccionar una unidad de medida de la lista para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de que desea eliminar esta unidad de medida? Esto puede fallar si tiene productos asociados.", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // 1. Llamar a la Capa de Negocio para eliminar
                    bool resultado = Log_Medida.Instancia.EliminarMedida(IDMedidaSeleccionada);

                    if (resultado)
                    {
                        MessageBox.Show("Unidad de medida eliminada correctamente.", "Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarCampos();
                        CargarMedidas();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ------------------------------------------------------------------
        // ## 3. Eventos de Control
        // ------------------------------------------------------------------

        private void unidadesgrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Solo si el clic es en una fila de datos válida
            if (e.RowIndex >= 0)
            {
                // Obtenemos la fila completa
                DataGridViewRow fila = unidadesgrid.Rows[e.RowIndex];

                // 1. Capturar ID
                IDMedidaSeleccionada = Convert.ToInt32(fila.Cells["MedidaID"].Value);

                // 2. Llenar los TextBoxes
                textcodigo.Text = IDMedidaSeleccionada.ToString();
                nombrecompletotxt.Text = fila.Cells["NombreUnidad"].Value.ToString();
            }
        }

        private void botonnuevo_Click(object sender, EventArgs e)
        {
            // Lógica del botón NUEVO: SOLO limpia los campos para empezar un nuevo registro
            LimpiarCampos();
        }

        private void botoncerrar_Click(object sender, EventArgs e)
        {
            this.Close(); // Cierra el formulario
        }

        // ------------------------------------------------------------------
        // ## 4. Métodos de Búsqueda y Placeholders
        // ------------------------------------------------------------------

        private void textboxbuscar_TextChanged(object sender, EventArgs e)
        {
            string textoBusqueda = textboxbuscar.Text.Trim().ToUpper();

            if (ListaOriginalMedidas == null) return;

            if (string.IsNullOrEmpty(textoBusqueda))
            {
                // Si el campo de búsqueda está vacío, muestra la lista completa
                unidadesgrid.DataSource = ListaOriginalMedidas;
            }
            else
            {
                // Filtra la lista original por el campo NombreUnidad
                var listaFiltrada = ListaOriginalMedidas
                    .Where(m => m.NombreUnidad.ToUpper().Contains(textoBusqueda))
                    .ToList();

                unidadesgrid.DataSource = listaFiltrada;
            }
        }

        // (Métodos Placeholders Originales)
        private void Buscar_SelectedIndexChanged(object sender, EventArgs e) { }
        private void botonbuscar_Click(object sender, EventArgs e) { }
        private void textcodigo_TextChanged(object sender, EventArgs e) { }
        private void Activo_CheckedChanged(object sender, EventArgs e) { }
        private void nombrecompletotxt_TextChanged(object sender, EventArgs e) { }
        private void historialgrid_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void Opciones_Click(object sender, EventArgs e) { }
        private void Regresar_Click(object sender, EventArgs e) { }
        private void groupBox3_Enter(object sender, EventArgs e) { }
    }
}