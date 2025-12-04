namespace CapadePresentacion
{
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Aquí puedes poner código si necesitas cargar algo al iniciar
        }


        // creamos un diccionario para los usuarios en memoria 
        private Dictionary<string, (string Password, string Rol)> usuarios =
            new Dictionary<string, (string, string)>()
        {
  
    { "coordinador1", ("123", "coordinadordetrafico") },
    { "jefe1", ("123", "jefedetrafico") }
        };


        private void button1_Click(object sender, EventArgs e)
        {
            string user = textBox1.Text.Trim();
            string pass = textBox2.Text.Trim();

            if (usuarios.ContainsKey(user) && usuarios[user].Password == pass)
            {
                string rol = usuarios[user].Rol;

                MessageBox.Show("Bienvenido " + user + " (" + rol + ")");

                // Abrir formulario según rol
                switch (rol)
                {
                    

                    case "coordinadordetrafico":
                        Forms.Coordinadordetrafico.PanelCoordinadorTrafico frmCoord = new Forms.Coordinadordetrafico.PanelCoordinadorTrafico();
                        frmCoord.Show();
                        this.Hide();
                        break;

                    case "jefedetrafico":
                        Forms.JefeTrafico.PanelJefeTrafico frmJefe = new Forms.JefeTrafico.PanelJefeTrafico();
                        frmJefe.Show();
                        this.Hide();
                        break;
                }
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtContrasena_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
