namespace CapadePresentacion.Forms.Coordinadordetrafico.CrudCliente
{
    partial class Crudclientes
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
            groupBox3 = new GroupBox();
            datagridconductores = new DataGridView();
            nuevo = new Button();
            Editar = new Button();
            Cerrar = new Button();
            botonbuscar = new Button();
            Buscar = new ComboBox();
            txtbuscar = new TextBox();
            groupBox2 = new GroupBox();
            correostxt = new Label();
            correotxt = new TextBox();
            ubigeotxt = new ComboBox();
            label2 = new Label();
            empresatxt = new TextBox();
            Activo = new CheckBox();
            codigo = new Label();
            label4 = new Label();
            empresa = new Label();
            label6 = new Label();
            telefonotxt = new TextBox();
            label8 = new Label();
            direcciontxt = new TextBox();
            nombrecompletotxt = new TextBox();
            codigotxt = new TextBox();
            licenciatxta = new TextBox();
            groupBox1 = new GroupBox();
            ordenesdecompragrid = new DataGridView();
            Opciones = new Button();
            Consultar = new Button();
            Agregar = new Button();
            Actualizar = new Button();
            Regresar = new Button();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)datagridconductores).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ordenesdecompragrid).BeginInit();
            SuspendLayout();
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(datagridconductores);
            groupBox3.Controls.Add(nuevo);
            groupBox3.Controls.Add(Editar);
            groupBox3.Controls.Add(Cerrar);
            groupBox3.Controls.Add(botonbuscar);
            groupBox3.Controls.Add(Buscar);
            groupBox3.Controls.Add(txtbuscar);
            groupBox3.Location = new Point(-1, 14);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(632, 206);
            groupBox3.TabIndex = 65;
            groupBox3.TabStop = false;
            groupBox3.Text = "Lista de conductores:";
            // 
            // datagridconductores
            // 
            datagridconductores.ColumnHeadersHeight = 29;
            datagridconductores.Location = new Point(13, 72);
            datagridconductores.Name = "datagridconductores";
            datagridconductores.RowHeadersWidth = 51;
            datagridconductores.Size = new Size(472, 119);
            datagridconductores.TabIndex = 0;
            datagridconductores.CellContentClick += datagridconductores_CellContentClick_1;
            // 
            // nuevo
            // 
            nuevo.Location = new Point(519, 54);
            nuevo.Name = "nuevo";
            nuevo.Size = new Size(94, 29);
            nuevo.TabIndex = 28;
            nuevo.Text = "nuevo";
            nuevo.UseVisualStyleBackColor = true;
            nuevo.Click += nuevo_Click;
            // 
            // Editar
            // 
            Editar.Location = new Point(519, 105);
            Editar.Name = "Editar";
            Editar.Size = new Size(94, 29);
            Editar.TabIndex = 29;
            Editar.Text = "Editar";
            Editar.UseVisualStyleBackColor = true;
            // 
            // Cerrar
            // 
            Cerrar.Location = new Point(519, 162);
            Cerrar.Name = "Cerrar";
            Cerrar.Size = new Size(94, 29);
            Cerrar.TabIndex = 30;
            Cerrar.Text = "Cerrar";
            Cerrar.UseVisualStyleBackColor = true;
            Cerrar.Click += Cerrar_Click;
            // 
            // botonbuscar
            // 
            botonbuscar.Location = new Point(375, 26);
            botonbuscar.Name = "botonbuscar";
            botonbuscar.Size = new Size(121, 30);
            botonbuscar.TabIndex = 31;
            botonbuscar.Text = "buscar";
            // 
            // Buscar
            // 
            Buscar.FormattingEnabled = true;
            Buscar.Location = new Point(11, 28);
            Buscar.Name = "Buscar";
            Buscar.Size = new Size(151, 28);
            Buscar.TabIndex = 25;
            Buscar.Text = "BuscarRUC";
            // 
            // txtbuscar
            // 
            txtbuscar.Location = new Point(168, 26);
            txtbuscar.Name = "txtbuscar";
            txtbuscar.Size = new Size(187, 27);
            txtbuscar.TabIndex = 27;
            txtbuscar.TextChanged += txtbuscar_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(correostxt);
            groupBox2.Controls.Add(correotxt);
            groupBox2.Controls.Add(ubigeotxt);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(empresatxt);
            groupBox2.Controls.Add(Activo);
            groupBox2.Controls.Add(codigo);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(empresa);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(telefonotxt);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(direcciontxt);
            groupBox2.Controls.Add(nombrecompletotxt);
            groupBox2.Controls.Add(codigotxt);
            groupBox2.Location = new Point(-1, 226);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(642, 227);
            groupBox2.TabIndex = 67;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos del conductor:";
            // 
            // correostxt
            // 
            correostxt.AutoSize = true;
            correostxt.Location = new Point(331, 140);
            correostxt.Name = "correostxt";
            correostxt.Size = new Size(55, 20);
            correostxt.TabIndex = 52;
            correostxt.Text = "correo:";
            // 
            // correotxt
            // 
            correotxt.Location = new Point(398, 137);
            correotxt.Name = "correotxt";
            correotxt.Size = new Size(203, 27);
            correotxt.TabIndex = 53;
            correotxt.TextChanged += correotxt_TextChanged;
            // 
            // ubigeotxt
            // 
            ubigeotxt.Location = new Point(398, 176);
            ubigeotxt.Name = "ubigeotxt";
            ubigeotxt.Size = new Size(203, 28);
            ubigeotxt.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 81);
            label2.Name = "label2";
            label2.Size = new Size(40, 20);
            label2.TabIndex = 40;
            label2.Text = "RUC:";
            // 
            // empresatxt
            // 
            empresatxt.Location = new Point(89, 107);
            empresatxt.Name = "empresatxt";
            empresatxt.Size = new Size(264, 27);
            empresatxt.TabIndex = 54;
            // 
            // Activo
            // 
            Activo.AutoSize = true;
            Activo.Location = new Point(491, 20);
            Activo.Name = "Activo";
            Activo.Size = new Size(73, 24);
            Activo.TabIndex = 33;
            Activo.Text = "Activo";
            Activo.UseVisualStyleBackColor = true;
            // 
            // codigo
            // 
            codigo.AutoSize = true;
            codigo.Location = new Point(10, 50);
            codigo.Name = "codigo";
            codigo.Size = new Size(61, 20);
            codigo.TabIndex = 39;
            codigo.Text = "Codigo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 176);
            label4.Name = "label4";
            label4.Size = new Size(75, 20);
            label4.TabIndex = 41;
            label4.Text = "Direccion:";
            // 
            // empresa
            // 
            empresa.AutoSize = true;
            empresa.Location = new Point(14, 107);
            empresa.Name = "empresa";
            empresa.Size = new Size(69, 20);
            empresa.TabIndex = 42;
            empresa.Text = "empresa:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(14, 140);
            label6.Name = "label6";
            label6.Size = new Size(70, 20);
            label6.TabIndex = 43;
            label6.Text = "Telefono:";
            // 
            // telefonotxt
            // 
            telefonotxt.Location = new Point(90, 140);
            telefonotxt.Name = "telefonotxt";
            telefonotxt.Size = new Size(235, 27);
            telefonotxt.TabIndex = 50;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(331, 176);
            label8.Name = "label8";
            label8.Size = new Size(61, 20);
            label8.TabIndex = 45;
            label8.Text = "Ubigeo:";
            // 
            // direcciontxt
            // 
            direcciontxt.Location = new Point(83, 173);
            direcciontxt.Name = "direcciontxt";
            direcciontxt.Size = new Size(242, 27);
            direcciontxt.TabIndex = 48;
            // 
            // nombrecompletotxt
            // 
            nombrecompletotxt.Location = new Point(83, 74);
            nombrecompletotxt.Name = "nombrecompletotxt";
            nombrecompletotxt.Size = new Size(380, 27);
            nombrecompletotxt.TabIndex = 46;
            // 
            // codigotxt
            // 
            codigotxt.Location = new Point(77, 43);
            codigotxt.Name = "codigotxt";
            codigotxt.Size = new Size(235, 27);
            codigotxt.TabIndex = 47;
            // 
            // licenciatxta
            // 
            licenciatxta.Location = new Point(631, -4);
            licenciatxta.Name = "licenciatxta";
            licenciatxta.Size = new Size(10, 27);
            licenciatxta.TabIndex = 51;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ordenesdecompragrid);
            groupBox1.Controls.Add(Opciones);
            groupBox1.Controls.Add(Consultar);
            groupBox1.Controls.Add(Agregar);
            groupBox1.Controls.Add(Actualizar);
            groupBox1.Controls.Add(Regresar);
            groupBox1.Location = new Point(-1, 449);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(629, 184);
            groupBox1.TabIndex = 66;
            groupBox1.TabStop = false;
            groupBox1.Text = "Historial de documentos:";
            // 
            // ordenesdecompragrid
            // 
            ordenesdecompragrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ordenesdecompragrid.Location = new Point(37, 26);
            ordenesdecompragrid.Name = "ordenesdecompragrid";
            ordenesdecompragrid.RowHeadersWidth = 51;
            ordenesdecompragrid.Size = new Size(430, 120);
            ordenesdecompragrid.TabIndex = 32;
            ordenesdecompragrid.CellContentClick += ordenesdecompragrid_CellContentClick;
            // 
            // Opciones
            // 
            Opciones.Location = new Point(493, 61);
            Opciones.Name = "Opciones";
            Opciones.Size = new Size(94, 29);
            Opciones.TabIndex = 34;
            Opciones.Text = "Opciones";
            Opciones.UseVisualStyleBackColor = true;
            // 
            // Consultar
            // 
            Consultar.Location = new Point(47, 152);
            Consultar.Name = "Consultar";
            Consultar.Size = new Size(94, 29);
            Consultar.TabIndex = 35;
            Consultar.Text = "Consultar";
            Consultar.UseVisualStyleBackColor = true;
            Consultar.Click += Consultar_Click;
            // 
            // Agregar
            // 
            Agregar.Location = new Point(147, 152);
            Agregar.Name = "Agregar";
            Agregar.Size = new Size(94, 29);
            Agregar.TabIndex = 36;
            Agregar.Text = "Agregar";
            Agregar.UseVisualStyleBackColor = true;
            Agregar.Click += Agregar_Click;
            // 
            // Actualizar
            // 
            Actualizar.Location = new Point(247, 152);
            Actualizar.Name = "Actualizar";
            Actualizar.Size = new Size(94, 29);
            Actualizar.TabIndex = 37;
            Actualizar.Text = "Actualizar";
            Actualizar.UseVisualStyleBackColor = true;
            Actualizar.Click += Actualizar_Click;
            // 
            // Regresar
            // 
            Regresar.Location = new Point(347, 152);
            Regresar.Name = "Regresar";
            Regresar.Size = new Size(94, 29);
            Regresar.TabIndex = 38;
            Regresar.Text = "Regresar";
            Regresar.UseVisualStyleBackColor = true;
            // 
            // Crudclientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 632);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(licenciatxta);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Crudclientes";
            Text = "Crudclientes";
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)datagridconductores).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ordenesdecompragrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox3;
        private DataGridView datagridconductores;
        private Button nuevo;
        private Button Editar;
        private Button Cerrar;
        private Button botonbuscar;
        private ComboBox Buscar;
        private TextBox txtbuscar;
        private GroupBox groupBox2;
        private Label label2;
        private CheckBox Activo;
        private Label codigo;
        private Label label4;
        private Label empresa;
        private TextBox licenciatxta;
        private Label label6;
        private TextBox telefonotxt;
        private Label label7;
        private TextBox empresatxt;
        private Label label8;
        private TextBox direcciontxt;
        private TextBox nombrecompletotxt;
        private TextBox codigotxt;
        private GroupBox groupBox1;
        private DataGridView ordenesdecompragrid;
        private Button Opciones;
        private Button Consultar;
        private Button Agregar;
        private Button Actualizar;
        private Button Regresar;
        private ComboBox ubigeotxt;
        private Label correostxt;
        private TextBox correotxt;
    }
}