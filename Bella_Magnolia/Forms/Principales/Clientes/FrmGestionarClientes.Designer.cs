namespace L1_GUI.Forms.Principales
{
    partial class FrmGestionarClientes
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
            dgvClientes = new DataGridView();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnVolver = new Button();
            txtApellido = new TextBox();
            label3 = new Label();
            label2 = new Label();
            txtNombre = new TextBox();
            btnAlta = new Button();
            label6 = new Label();
            groupBox1 = new GroupBox();
            txtWhatsApp = new TextBox();
            label5 = new Label();
            label10 = new Label();
            txtDNI = new TextBox();
            txtDia = new TextBox();
            label8 = new Label();
            label9 = new Label();
            txtAño = new TextBox();
            txtMes = new TextBox();
            groupBox2 = new GroupBox();
            txtBuscarPorNombre = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(11, 9);
            label1.Name = "label1";
            label1.Size = new Size(559, 53);
            label1.TabIndex = 14;
            label1.Text = "GESTION DE CLIENTE";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvClientes.ColumnHeadersHeight = 29;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvClientes.GridColor = SystemColors.InactiveCaption;
            dgvClientes.Location = new Point(11, 341);
            dgvClientes.Margin = new Padding(3, 2, 3, 2);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersWidth = 51;
            dgvClientes.Size = new Size(531, 181);
            dgvClientes.TabIndex = 15;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = SystemColors.GradientInactiveCaption;
            btnModificar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnModificar.Location = new Point(423, 541);
            btnModificar.Margin = new Padding(3, 2, 3, 2);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(116, 42);
            btnModificar.TabIndex = 10;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = SystemColors.GradientInactiveCaption;
            btnEliminar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnEliminar.Location = new Point(272, 541);
            btnEliminar.Margin = new Padding(3, 2, 3, 2);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(116, 42);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Dar de baja";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(435, 700);
            btnVolver.Margin = new Padding(3, 2, 3, 2);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(116, 42);
            btnVolver.TabIndex = 11;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // txtApellido
            // 
            txtApellido.BackColor = SystemColors.GradientInactiveCaption;
            txtApellido.Location = new Point(235, 80);
            txtApellido.Margin = new Padding(3, 2, 3, 2);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(305, 30);
            txtApellido.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(11, 80);
            label3.Name = "label3";
            label3.Size = new Size(92, 28);
            label3.TabIndex = 9;
            label3.Text = "Apellido:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(11, 30);
            label2.Name = "label2";
            label2.Size = new Size(92, 28);
            label2.TabIndex = 7;
            label2.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtNombre.Location = new Point(235, 30);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(305, 30);
            txtNombre.TabIndex = 0;
            // 
            // btnAlta
            // 
            btnAlta.BackColor = SystemColors.GradientInactiveCaption;
            btnAlta.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnAlta.Location = new Point(426, 285);
            btnAlta.Margin = new Padding(3, 2, 3, 2);
            btnAlta.Name = "btnAlta";
            btnAlta.Size = new Size(116, 42);
            btnAlta.TabIndex = 7;
            btnAlta.Text = "Dar de alta";
            btnAlta.UseVisualStyleBackColor = false;
            btnAlta.Click += btnAlta_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(11, 230);
            label6.Name = "label6";
            label6.Size = new Size(121, 28);
            label6.TabIndex = 15;
            label6.Text = "Nacimiento:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtWhatsApp);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(btnEliminar);
            groupBox1.Controls.Add(btnModificar);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(txtDNI);
            groupBox1.Controls.Add(dgvClientes);
            groupBox1.Controls.Add(txtDia);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(txtAño);
            groupBox1.Controls.Add(txtMes);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btnAlta);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtApellido);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 65);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(559, 615);
            groupBox1.TabIndex = 40;
            groupBox1.TabStop = false;
            // 
            // txtWhatsApp
            // 
            txtWhatsApp.BackColor = SystemColors.GradientInactiveCaption;
            txtWhatsApp.Location = new Point(234, 180);
            txtWhatsApp.Margin = new Padding(3, 2, 3, 2);
            txtWhatsApp.MaxLength = 20;
            txtWhatsApp.Name = "txtWhatsApp";
            txtWhatsApp.Size = new Size(305, 30);
            txtWhatsApp.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(10, 180);
            label5.Name = "label5";
            label5.Size = new Size(111, 28);
            label5.TabIndex = 40;
            label5.Text = "WhatsApp:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(11, 130);
            label10.Name = "label10";
            label10.Size = new Size(81, 28);
            label10.TabIndex = 38;
            label10.Text = "N° DNI:";
            // 
            // txtDNI
            // 
            txtDNI.BackColor = SystemColors.GradientInactiveCaption;
            txtDNI.Location = new Point(234, 130);
            txtDNI.Margin = new Padding(3, 2, 3, 2);
            txtDNI.MaxLength = 8;
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(305, 30);
            txtDNI.TabIndex = 2;
            txtDNI.KeyPress += txtDNI_KeyPress;
            // 
            // txtDia
            // 
            txtDia.BackColor = SystemColors.GradientInactiveCaption;
            txtDia.Location = new Point(235, 230);
            txtDia.Margin = new Padding(3, 2, 3, 2);
            txtDia.MaxLength = 2;
            txtDia.Name = "txtDia";
            txtDia.Size = new Size(68, 30);
            txtDia.TabIndex = 4;
            txtDia.KeyPress += txtDia_KeyPress;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(410, 230);
            label8.Name = "label8";
            label8.Size = new Size(20, 28);
            label8.TabIndex = 36;
            label8.Text = "/";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(309, 230);
            label9.Name = "label9";
            label9.Size = new Size(20, 28);
            label9.TabIndex = 35;
            label9.Text = "/";
            // 
            // txtAño
            // 
            txtAño.BackColor = SystemColors.GradientInactiveCaption;
            txtAño.Location = new Point(437, 230);
            txtAño.Margin = new Padding(3, 2, 3, 2);
            txtAño.MaxLength = 4;
            txtAño.Name = "txtAño";
            txtAño.Size = new Size(105, 30);
            txtAño.TabIndex = 6;
            txtAño.KeyPress += txtAño_KeyPress;
            // 
            // txtMes
            // 
            txtMes.BackColor = SystemColors.GradientInactiveCaption;
            txtMes.Location = new Point(336, 230);
            txtMes.Margin = new Padding(3, 2, 3, 2);
            txtMes.MaxLength = 2;
            txtMes.Name = "txtMes";
            txtMes.Size = new Size(68, 30);
            txtMes.TabIndex = 5;
            txtMes.KeyPress += txtMes_KeyPress;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtBuscarPorNombre);
            groupBox2.Font = new Font("Segoe UI Semilight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(11, 527);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(244, 72);
            groupBox2.TabIndex = 42;
            groupBox2.TabStop = false;
            groupBox2.Text = "Buscar:";
            // 
            // txtBuscarPorNombre
            // 
            txtBuscarPorNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscarPorNombre.Location = new Point(19, 26);
            txtBuscarPorNombre.Margin = new Padding(3, 2, 3, 2);
            txtBuscarPorNombre.Name = "txtBuscarPorNombre";
            txtBuscarPorNombre.Size = new Size(209, 30);
            txtBuscarPorNombre.TabIndex = 8;
            txtBuscarPorNombre.TextChanged += txtBuscarPorNombre_TextChanged;
            // 
            // FrmGestionarClientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(582, 753);
            Controls.Add(btnVolver);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmGestionarClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmGestionarClientes";
            FormClosed += FrmGestionarClientes_FormClosed;
            Load += FrmGestionarClientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private DataGridView dgvClientes;
        private Button btnEliminar;
        private Button btnModificar;
        private Button btnVolver;
        private TextBox txtApellido;
        private Label label3;
        private Label label2;
        private TextBox txtNombre;
        private Button btnAlta;
        private Label label6;
        private GroupBox groupBox1;
        private TextBox txtDia;
        private Label label8;
        private Label label9;
        private TextBox txtMes;
        private Label label10;
        private TextBox txtDNI;
        private TextBox txtAño;
        private TextBox txtWhatsApp;
        private Label label5;
        private TextBox txtBuscarPorNombre;
        private GroupBox groupBox2;
    }
}