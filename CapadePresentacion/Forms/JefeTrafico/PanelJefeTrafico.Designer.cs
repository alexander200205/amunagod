namespace CapadePresentacion.Forms.JefeTrafico
{
    partial class PanelJefeTrafico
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
            button1 = new Button();
            button2 = new Button();
            panel1 = new Panel();
            cerrarsesiontxt = new Button();
            label1 = new Label();
            panel2 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.Font = new Font("Swis721 Blk BT", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Goldenrod;
            label2.Location = new Point(428, 9);
            label2.Name = "label2";
            label2.Size = new Size(614, 32);
            label2.TabIndex = 21;
            label2.Text = "PANEL JEFE TRAFICO";
            // 
            // button1
            // 
            button1.BackColor = Color.DarkGoldenrod;
            button1.Font = new Font("Britannic Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(7, 109);
            button1.Name = "button1";
            button1.Size = new Size(269, 56);
            button1.TabIndex = 22;
            button1.Text = "GUIA DE TRANSPORTE";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkGoldenrod;
            button2.Font = new Font("Britannic Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(7, 181);
            button2.Name = "button2";
            button2.Size = new Size(269, 58);
            button2.TabIndex = 23;
            button2.Text = "ORDEN DE TRANSPORTE";
            button2.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Goldenrod;
            panel1.Controls.Add(cerrarsesiontxt);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button2);
            panel1.Location = new Point(-11, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(276, 700);
            panel1.TabIndex = 24;
            // 
            // cerrarsesiontxt
            // 
            cerrarsesiontxt.BackColor = Color.DarkGoldenrod;
            cerrarsesiontxt.Font = new Font("Britannic Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cerrarsesiontxt.ForeColor = Color.White;
            cerrarsesiontxt.Location = new Point(7, 618);
            cerrarsesiontxt.Name = "cerrarsesiontxt";
            cerrarsesiontxt.Size = new Size(269, 58);
            cerrarsesiontxt.TabIndex = 26;
            cerrarsesiontxt.Text = "CERRAR SESION";
            cerrarsesiontxt.UseVisualStyleBackColor = false;
            cerrarsesiontxt.Click += cerrarsesiontxt_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Swis721 BlkCn BT", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(7, 0);
            label1.Name = "label1";
            label1.Size = new Size(314, 80);
            label1.TabIndex = 25;
            label1.Text = "BIENVENIDO JEFE\r\nALEXANDER\r\n";
            label1.Click += label1_Click;
            // 
            // panel2
            // 
            panel2.Location = new Point(271, 44);
            panel2.Name = "panel2";
            panel2.Size = new Size(640, 632);
            panel2.TabIndex = 25;
            // 
            // PanelJefeTrafico
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(914, 673);
            Controls.Add(panel2);
            Controls.Add(label2);
            Controls.Add(panel1);
            ForeColor = Color.White;
            Margin = new Padding(3, 4, 3, 4);
            Name = "PanelJefeTrafico";
            Text = "JefeTrafico";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label2;
        private Button button1;
        private Button button2;
        private Panel panel1;
        private Label label1;
        private Button cerrarsesiontxt;
        private Panel panel2;
    }
}