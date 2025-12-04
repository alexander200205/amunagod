using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapadePresentacion.Forms.JefeTrafico
{
    public partial class PanelJefeTrafico : Form
    {
        public PanelJefeTrafico()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cerrarsesiontxt_Click(object sender, EventArgs e)
        {

            this.Hide();

            // Abre nuevamente el formulario Inicio
            Inicio formInicio = new Inicio();
            formInicio.Show();

        }
    }
}
