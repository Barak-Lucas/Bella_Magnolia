namespace L1_GUI.Forms.Pop_Ups.Modificadores
{
    partial class FrmModifEmpleada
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            label5 = new Label();
            txtWhatsApp = new TextBox();
            label10 = new Label();
            btnCancelar = new Button();
            txtDNI = new TextBox();
            btnModificar = new Button();
            txtDia = new TextBox();
            txtNombre = new TextBox();
            label8 = new Label();
            txtApellido = new TextBox();
            label9 = new Label();
            label3 = new Label();
            txtAño = new TextBox();
            label2 = new Label();
            txtMes = new TextBox();
            label6 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(8, 9);
            label1.Name = "label1";
            label1.Size = new Size(562, 54);
            label1.TabIndex = 27;
            label1.Text = "MODIFICANDO EMPLEADA";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtWhatsApp);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(btnCancelar);
            groupBox1.Controls.Add(txtDNI);
            groupBox1.Controls.Add(btnModificar);
            groupBox1.Controls.Add(txtDia);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtApellido);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtAño);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtMes);
            groupBox1.Controls.Add(label6);
            groupBox1.Location = new Point(42, 66);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(498, 445);
            groupBox1.TabIndex = 284;
            groupBox1.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(21, 239);
            label5.Name = "label5";
            label5.Size = new Size(111, 28);
            label5.TabIndex = 54;
            label5.Text = "WhatsApp:";
            // 
            // txtWhatsApp
            // 
            txtWhatsApp.BackColor = SystemColors.GradientInactiveCaption;
            txtWhatsApp.Location = new Point(149, 239);
            txtWhatsApp.Margin = new Padding(3, 2, 3, 2);
            txtWhatsApp.MaxLength = 20;
            txtWhatsApp.Name = "txtWhatsApp";
            txtWhatsApp.Size = new Size(305, 27);
            txtWhatsApp.TabIndex = 3;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(22, 175);
            label10.Name = "label10";
            label10.Size = new Size(81, 28);
            label10.TabIndex = 52;
            label10.Text = "N° DNI:";
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = SystemColors.GradientInactiveCaption;
            btnCancelar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCancelar.Location = new Point(311, 382);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(134, 42);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // txtDNI
            // 
            txtDNI.BackColor = SystemColors.GradientInactiveCaption;
            txtDNI.Location = new Point(149, 172);
            txtDNI.Margin = new Padding(3, 2, 3, 2);
            txtDNI.MaxLength = 8;
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(305, 27);
            txtDNI.TabIndex = 2;
            txtDNI.KeyPress += txtDNI_KeyPress;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = SystemColors.GradientInactiveCaption;
            btnModificar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnModificar.Location = new Point(101, 382);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(134, 42);
            btnModificar.TabIndex = 7;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // txtDia
            // 
            txtDia.BackColor = SystemColors.GradientInactiveCaption;
            txtDia.Location = new Point(149, 303);
            txtDia.Margin = new Padding(3, 2, 3, 2);
            txtDia.MaxLength = 2;
            txtDia.Name = "txtDia";
            txtDia.Size = new Size(68, 27);
            txtDia.TabIndex = 4;
            txtDia.KeyPress += txtDia_KeyPress;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtNombre.Location = new Point(150, 52);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(305, 27);
            txtNombre.TabIndex = 0;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(324, 302);
            label8.Name = "label8";
            label8.Size = new Size(20, 28);
            label8.TabIndex = 51;
            label8.Text = "/";
            // 
            // txtApellido
            // 
            txtApellido.BackColor = SystemColors.GradientInactiveCaption;
            txtApellido.Location = new Point(150, 113);
            txtApellido.Margin = new Padding(3, 2, 3, 2);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(305, 27);
            txtApellido.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(222, 302);
            label9.Name = "label9";
            label9.Size = new Size(20, 28);
            label9.TabIndex = 50;
            label9.Text = "/";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(22, 113);
            label3.Name = "label3";
            label3.Size = new Size(92, 28);
            label3.TabIndex = 47;
            label3.Text = "Apellido:";
            // 
            // txtAño
            // 
            txtAño.BackColor = SystemColors.GradientInactiveCaption;
            txtAño.Location = new Point(350, 303);
            txtAño.Margin = new Padding(3, 2, 3, 2);
            txtAño.MaxLength = 4;
            txtAño.Name = "txtAño";
            txtAño.Size = new Size(105, 27);
            txtAño.TabIndex = 6;
            txtAño.KeyPress += txtAño_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(22, 48);
            label2.Name = "label2";
            label2.Size = new Size(92, 28);
            label2.TabIndex = 46;
            label2.Text = "Nombre:";
            // 
            // txtMes
            // 
            txtMes.BackColor = SystemColors.GradientInactiveCaption;
            txtMes.Location = new Point(249, 303);
            txtMes.Margin = new Padding(3, 2, 3, 2);
            txtMes.MaxLength = 2;
            txtMes.Name = "txtMes";
            txtMes.Size = new Size(68, 27);
            txtMes.TabIndex = 5;
            txtMes.KeyPress += txtMes_KeyPress;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(21, 304);
            label6.Name = "label6";
            label6.Size = new Size(121, 28);
            label6.TabIndex = 49;
            label6.Text = "Nacimiento:";
            // 
            // FrmModifEmpleada
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(582, 553);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "FrmModifEmpleada";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Modificar empleada";
            Load += FrmModifEmpleada_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label label10;
        private Button btnCancelar;
        private TextBox txtDNI;
        private Button btnModificar;
        private TextBox txtDia;
        private TextBox txtNombre;
        private Label label8;
        private TextBox txtApellido;
        private Label label9;
        private Label label3;
        private TextBox txtAño;
        private Label label2;
        private TextBox txtMes;
        private Label label6;
        private Label label5;
        private TextBox txtWhatsApp;
    }
}