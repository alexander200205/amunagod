namespace CapadePresentacion.Forms.Coordinadordetrafico.CrudUnidad
{
    partial class CrudUnidad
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
            botonbuscar = new Button();
            textcodigo = new TextBox();
            nombrecompletotxt = new TextBox();
            label2 = new Label();
            codigo = new Label();
            Actualizar = new Button();
            Agregar = new Button();
            botoncerrar = new Button();
            botoneditar = new Button();
            botonnuevo = new Button();
            textboxbuscar = new TextBox();
            unidadesgrid = new DataGridView();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)unidadesgrid).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // botonbuscar
            // 
            botonbuscar.Location = new Point(406, 26);
            botonbuscar.Name = "botonbuscar";
            botonbuscar.Size = new Size(94, 29);
            botonbuscar.TabIndex = 83;
            botonbuscar.Text = "Buscar";
            botonbuscar.UseVisualStyleBackColor = true;
            botonbuscar.Click += botonbuscar_Click;
            // 
            // textcodigo
            // 
            textcodigo.Location = new Point(162, 53);
            textcodigo.Name = "textcodigo";
            textcodigo.Size = new Size(380, 27);
            textcodigo.TabIndex = 77;
            textcodigo.TextChanged += textcodigo_TextChanged;
            // 
            // nombrecompletotxt
            // 
            nombrecompletotxt.Location = new Point(162, 96);
            nombrecompletotxt.Name = "nombrecompletotxt";
            nombrecompletotxt.Size = new Size(380, 27);
            nombrecompletotxt.TabIndex = 76;
            nombrecompletotxt.TextChanged += nombrecompletotxt_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 96);
            label2.Name = "label2";
            label2.Size = new Size(133, 20);
            label2.TabIndex = 70;
            label2.Text = "NombreCompleto:";
            // 
            // codigo
            // 
            codigo.AutoSize = true;
            codigo.Location = new Point(42, 53);
            codigo.Name = "codigo";
            codigo.Size = new Size(61, 20);
            codigo.TabIndex = 69;
            codigo.Text = "Codigo:";
            // 
            // Actualizar
            // 
            Actualizar.Location = new Point(383, 194);
            Actualizar.Name = "Actualizar";
            Actualizar.Size = new Size(94, 29);
            Actualizar.TabIndex = 67;
            Actualizar.Text = "Actualizar";
            Actualizar.UseVisualStyleBackColor = true;
            Actualizar.Click += Actualizar_Click;
            // 
            // Agregar
            // 
            Agregar.Location = new Point(383, 116);
            Agregar.Name = "Agregar";
            Agregar.Size = new Size(94, 29);
            Agregar.TabIndex = 66;
            Agregar.Text = "Agregar";
            Agregar.UseVisualStyleBackColor = true;
            Agregar.Click += Agregar_Click;
            // 
            // botoncerrar
            // 
            botoncerrar.Location = new Point(552, 0);
            botoncerrar.Name = "botoncerrar";
            botoncerrar.Size = new Size(94, 29);
            botoncerrar.TabIndex = 60;
            botoncerrar.Text = "Cerrar";
            botoncerrar.UseVisualStyleBackColor = true;
            botoncerrar.Click += botoncerrar_Click;
            // 
            // botoneditar
            // 
            botoneditar.Location = new Point(267, 194);
            botoneditar.Name = "botoneditar";
            botoneditar.Size = new Size(94, 29);
            botoneditar.TabIndex = 59;
            botoneditar.Text = "Eliminar";
            botoneditar.UseVisualStyleBackColor = true;
            botoneditar.Click += botoneditar_Click;
            // 
            // botonnuevo
            // 
            botonnuevo.Location = new Point(267, 116);
            botonnuevo.Name = "botonnuevo";
            botonnuevo.Size = new Size(94, 29);
            botonnuevo.TabIndex = 58;
            botonnuevo.Text = "nuevo";
            botonnuevo.UseVisualStyleBackColor = true;
            botonnuevo.Click += botonnuevo_Click;
            // 
            // textboxbuscar
            // 
            textboxbuscar.Location = new Point(213, 26);
            textboxbuscar.Name = "textboxbuscar";
            textboxbuscar.Size = new Size(187, 27);
            textboxbuscar.TabIndex = 57;
            textboxbuscar.TextChanged += textboxbuscar_TextChanged;
            // 
            // unidadesgrid
            // 
            unidadesgrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            unidadesgrid.Location = new Point(6, 76);
            unidadesgrid.Name = "unidadesgrid";
            unidadesgrid.RowHeadersWidth = 51;
            unidadesgrid.Size = new Size(186, 198);
            unidadesgrid.TabIndex = 56;
            unidadesgrid.CellContentClick += unidadesgrid_CellContentClick;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(codigo);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(nombrecompletotxt);
            groupBox2.Controls.Add(textcodigo);
            groupBox2.Location = new Point(15, 303);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(631, 158);
            groupBox2.TabIndex = 87;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos de la unidad:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(botonnuevo);
            groupBox3.Controls.Add(Actualizar);
            groupBox3.Controls.Add(botoneditar);
            groupBox3.Controls.Add(Agregar);
            groupBox3.Controls.Add(botonbuscar);
            groupBox3.Controls.Add(botoncerrar);
            groupBox3.Controls.Add(textboxbuscar);
            groupBox3.Controls.Add(unidadesgrid);
            groupBox3.Location = new Point(0, 0);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(646, 297);
            groupBox3.TabIndex = 88;
            groupBox3.TabStop = false;
            groupBox3.Text = "Lista de unidades:";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // CrudUnidad
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 632);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CrudUnidad";
            Text = "CrudUnidad";
            ((System.ComponentModel.ISupportInitialize)unidadesgrid).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button botonbuscar;
        private TextBox textcodigo;
        private TextBox nombrecompletotxt;
        private Label label2;
        private Label codigo;
        private Button Actualizar;
        private Button Agregar;
        private Button botoncerrar;
        private Button botoneditar;
        private Button botonnuevo;
        private TextBox textboxbuscar;
        private DataGridView unidadesgrid;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
    }
}