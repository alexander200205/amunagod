using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapadePresentacion.Forms.Coordinadordetrafico.CrudCliente;
using CapadePresentacion.Forms.Coordinadordetrafico.CrudUnidad;

namespace CapadePresentacion.Forms.Coordinadordetrafico
{
    public partial class PanelCoordinadorTrafico : Form
    {
        public PanelCoordinadorTrafico()
        {
            InitializeComponent();
        }

        private void cerrarsesiontxt_Click(object sender, EventArgs e)
        {
            this.Hide();

            // Abre nuevamente el formulario Inicio
            Inicio formInicio = new Inicio();
            formInicio.Show();

        }

        private void AbrirFormularioEnPanel(object FormHijo)
        {
            // Cierra el formulario actual si existe uno en el PanelMostrador
            if (this.PanelMostrador.Controls.Count > 0)
            {
                // Elimina el control (el formulario hijo anterior) en la posición 0
                this.PanelMostrador.Controls.RemoveAt(0);
            }

            // Convierte el objeto a un Form
            Form fh = FormHijo as Form;

            // Configuración clave para que sea un formulario hijo dentro de un Panel
            fh.TopLevel = false;
            fh.Dock = DockStyle.Fill; // Hace que ocupe todo el espacio del panel

            // Añade el formulario al panel y lo muestra
            this.PanelMostrador.Controls.Add(fh);
            this.PanelMostrador.Tag = fh;
            fh.Show();
        }

        private void PanelMostrador_Paint(object sender, PaintEventArgs e)
        {



        }

        private void GestionClientes_Click(object sender, EventArgs e)
        {
            Crudclientes formCliente = new Coordinadordetrafico.CrudCliente.Crudclientes();
            AbrirFormularioEnPanel(formCliente);

        }

        private void GestionUnidades_Click(object sender, EventArgs e)
        {
            CrudUnidad.CrudUnidad formUnidad = new Coordinadordetrafico.CrudUnidad.CrudUnidad();
            AbrirFormularioEnPanel(formUnidad);

        }

        private void GestionVehiculos_Click(object sender, EventArgs e)
        {

        }

        private void GestionRutas_Click(object sender, EventArgs e)
        {

        }

        private void GestionCondicionesPago_Click(object sender, EventArgs e)
        {

        }

        private void GestionMonedas_Click(object sender, EventArgs e)
        {

        }
    }
}
