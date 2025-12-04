namespace CapadePresentacion.Forms.Coordinadordetrafico
{
    partial class PanelCoordinadorTrafico
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label2 = new Label();
            GestionUnidades = new Button();
            GestionClientes = new Button();
            label1 = new Label();
            cerrarsesiontxt = new Button();
            panel1 = new Panel();
            GestionRutas = new Button();
            GestionCondicionesPago = new Button();
            GestionMonedas = new Button();
            GestionVehiculos = new Button();
            PanelMostrador = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkGoldenrod;
            label2.Location = new Point(392, 9);
            label2.Name = "label2";
            label2.Size = new Size(405, 32);
            label2.TabIndex = 22;
            label2.Text = "BIENVENIDO AL PANEL COORDINADOR TRAFICO";
            // 
            // GestionUnidades
            // 
            GestionUnidades.BackColor = Color.DarkGoldenrod;
            GestionUnidades.Font = new Font("Britannic Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            GestionUnidades.ForeColor = Color.White;
            GestionUnidades.Location = new Point(0, 180);
            GestionUnidades.Name = "GestionUnidades";
            GestionUnidades.Size = new Size(269, 65);
            GestionUnidades.TabIndex = 23;
            GestionUnidades.Text = "GESTIONAR UNIDADES DE MEDIDA";
            GestionUnidades.UseVisualStyleBackColor = false;
            GestionUnidades.Click += GestionUnidades_Click;
            // 
            // GestionClientes
            // 
            GestionClientes.BackColor = Color.DarkGoldenrod;
            GestionClientes.Font = new Font("Britannic Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            GestionClientes.ForeColor = Color.White;
            GestionClientes.Location = new Point(0, 96);
            GestionClientes.Name = "GestionClientes";
            GestionClientes.Size = new Size(269, 56);
            GestionClientes.TabIndex = 22;
            GestionClientes.Text = "GESTIONAR CLIENTES";
            GestionClientes.UseVisualStyleBackColor = false;
            GestionClientes.Click += GestionClientes_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Swis721 BlkCn BT", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(7, 0);
            label1.Name = "label1";
            label1.Size = new Size(314, 80);
            label1.TabIndex = 25;
            label1.Text = "BIENVENIDO COORDINADOR \r\nALEXANDER\r\n";
            // 
            // cerrarsesiontxt
            // 
            cerrarsesiontxt.BackColor = Color.DarkGoldenrod;
            cerrarsesiontxt.Font = new Font("Britannic Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cerrarsesiontxt.ForeColor = Color.White;
            cerrarsesiontxt.Location = new Point(0, 617);
            cerrarsesiontxt.Name = "cerrarsesiontxt";
            cerrarsesiontxt.Size = new Size(269, 58);
            cerrarsesiontxt.TabIndex = 26;
            cerrarsesiontxt.Text = "CERRAR SESION";
            cerrarsesiontxt.UseVisualStyleBackColor = false;
            cerrarsesiontxt.Click += cerrarsesiontxt_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Goldenrod;
            panel1.Controls.Add(GestionRutas);
            panel1.Controls.Add(GestionCondicionesPago);
            panel1.Controls.Add(GestionMonedas);
            panel1.Controls.Add(GestionVehiculos);
            panel1.Controls.Add(cerrarsesiontxt);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(GestionClientes);
            panel1.Controls.Add(GestionUnidades);
            panel1.Location = new Point(3, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(269, 700);
            panel1.TabIndex = 25;
            // 
            // GestionRutas
            // 
            GestionRutas.BackColor = Color.DarkGoldenrod;
            GestionRutas.Font = new Font("Britannic Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            GestionRutas.ForeColor = Color.White;
            GestionRutas.Location = new Point(0, 342);
            GestionRutas.Name = "GestionRutas";
            GestionRutas.Size = new Size(269, 56);
            GestionRutas.TabIndex = 30;
            GestionRutas.Text = "GESTIONAR RUTAS";
            GestionRutas.UseVisualStyleBackColor = false;
            GestionRutas.Click += GestionRutas_Click;
            // 
            // GestionCondicionesPago
            // 
            GestionCondicionesPago.BackColor = Color.DarkGoldenrod;
            GestionCondicionesPago.Font = new Font("Britannic Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            GestionCondicionesPago.ForeColor = Color.White;
            GestionCondicionesPago.Location = new Point(0, 420);
            GestionCondicionesPago.Name = "GestionCondicionesPago";
            GestionCondicionesPago.Size = new Size(269, 65);
            GestionCondicionesPago.TabIndex = 29;
            GestionCondicionesPago.Text = "GESTIONAR CONDICIONES DE PAGO";
            GestionCondicionesPago.UseVisualStyleBackColor = false;
            GestionCondicionesPago.Click += GestionCondicionesPago_Click;
            // 
            // GestionMonedas
            // 
            GestionMonedas.BackColor = Color.DarkGoldenrod;
            GestionMonedas.Font = new Font("Britannic Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            GestionMonedas.ForeColor = Color.White;
            GestionMonedas.Location = new Point(0, 507);
            GestionMonedas.Name = "GestionMonedas";
            GestionMonedas.Size = new Size(269, 56);
            GestionMonedas.TabIndex = 28;
            GestionMonedas.Text = "GESTIONAR MONEDAS";
            GestionMonedas.UseVisualStyleBackColor = false;
            GestionMonedas.Click += GestionMonedas_Click;
            // 
            // GestionVehiculos
            // 
            GestionVehiculos.BackColor = Color.DarkGoldenrod;
            GestionVehiculos.Font = new Font("Britannic Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            GestionVehiculos.ForeColor = Color.White;
            GestionVehiculos.Location = new Point(-3, 266);
            GestionVehiculos.Name = "GestionVehiculos";
            GestionVehiculos.Size = new Size(269, 56);
            GestionVehiculos.TabIndex = 27;
            GestionVehiculos.Text = "GESTIONAR VEHICULOS";
            GestionVehiculos.UseVisualStyleBackColor = false;
            GestionVehiculos.Click += GestionVehiculos_Click;
            // 
            // PanelMostrador
            // 
            PanelMostrador.Location = new Point(275, 43);
            PanelMostrador.Name = "PanelMostrador";
            PanelMostrador.Size = new Size(643, 632);
            PanelMostrador.TabIndex = 26;
            PanelMostrador.Paint += PanelMostrador_Paint;
            // 
            // PanelCoordinadorTrafico
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 673);
            Controls.Add(PanelMostrador);
            Controls.Add(panel1);
            Controls.Add(label2);
            Name = "PanelCoordinadorTrafico";
            Text = "PanelCoordinadorTrafico";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label2;
        private Button GestionUnidades;
        private Button GestionClientes;
        private Label label1;
        private Button cerrarsesiontxt;
        private Panel panel1;
        private Button GestionVehiculos;
        private Button GestionMonedas;
        private Button GestionRutas;
        private Button GestionCondicionesPago;
        private Panel PanelMostrador;
    }
}