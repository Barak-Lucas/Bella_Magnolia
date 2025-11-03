namespace L1_GUI.Forms.Principales
{
    partial class frmServicios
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
            btnVolver = new Button();
            label1 = new Label();
            gbCartera = new GroupBox();
            btnEliminar = new Button();
            btnModificar = new Button();
            txtBuscarPorNumero = new TextBox();
            label7 = new Label();
            label4 = new Label();
            txtBuscarPorNombre = new TextBox();
            dgvServicios = new DataGridView();
            label2 = new Label();
            groupBox1 = new GroupBox();
            btnAlta = new Button();
            txtDescr = new TextBox();
            label5 = new Label();
            txtNombre = new TextBox();
            label3 = new Label();
            label11 = new Label();
            txtPrecio = new TextBox();
            gbCartera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(1255, 679);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 14;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(-299, -131);
            label1.Name = "label1";
            label1.Size = new Size(1398, 54);
            label1.TabIndex = 12;
            label1.Text = "CARTERA DE CLIENTES";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbCartera
            // 
            gbCartera.Controls.Add(btnEliminar);
            gbCartera.Controls.Add(btnModificar);
            gbCartera.Controls.Add(txtBuscarPorNumero);
            gbCartera.Controls.Add(label7);
            gbCartera.Controls.Add(label4);
            gbCartera.Controls.Add(txtBuscarPorNombre);
            gbCartera.Controls.Add(dgvServicios);
            gbCartera.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbCartera.Location = new Point(578, 82);
            gbCartera.Margin = new Padding(3, 4, 3, 4);
            gbCartera.Name = "gbCartera";
            gbCartera.Padding = new Padding(3, 4, 3, 4);
            gbCartera.Size = new Size(832, 486);
            gbCartera.TabIndex = 13;
            gbCartera.TabStop = false;
            gbCartera.Text = "Servicios disponibles";
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = SystemColors.GradientInactiveCaption;
            btnEliminar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnEliminar.Location = new Point(677, 404);
            btnEliminar.Margin = new Padding(3, 4, 3, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(134, 42);
            btnEliminar.TabIndex = 29;
            btnEliminar.Text = "Dar de baja";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = SystemColors.GradientInactiveCaption;
            btnModificar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnModificar.Location = new Point(452, 404);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(134, 42);
            btnModificar.TabIndex = 26;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // txtBuscarPorNumero
            // 
            txtBuscarPorNumero.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscarPorNumero.Location = new Point(700, 57);
            txtBuscarPorNumero.Margin = new Padding(3, 4, 3, 4);
            txtBuscarPorNumero.Name = "txtBuscarPorNumero";
            txtBuscarPorNumero.Size = new Size(111, 30);
            txtBuscarPorNumero.TabIndex = 2;
            txtBuscarPorNumero.TextChanged += txtBuscarPorNumero_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(550, 55);
            label7.Name = "label7";
            label7.Size = new Size(144, 28);
            label7.TabIndex = 25;
            label7.Text = "N° de servicio:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(27, 55);
            label4.Name = "label4";
            label4.Size = new Size(191, 28);
            label4.TabIndex = 24;
            label4.Text = "Buscar por nombre:";
            // 
            // txtBuscarPorNombre
            // 
            txtBuscarPorNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscarPorNombre.Location = new Point(224, 57);
            txtBuscarPorNombre.Margin = new Padding(3, 4, 3, 4);
            txtBuscarPorNombre.Name = "txtBuscarPorNombre";
            txtBuscarPorNombre.Size = new Size(182, 30);
            txtBuscarPorNombre.TabIndex = 1;
            txtBuscarPorNombre.TextChanged += txtBuscarPorNombre_TextChanged;
            // 
            // dgvServicios
            // 
            dgvServicios.AllowUserToAddRows = false;
            dgvServicios.AllowUserToDeleteRows = false;
            dgvServicios.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvServicios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicios.GridColor = SystemColors.InactiveCaption;
            dgvServicios.Location = new Point(27, 95);
            dgvServicios.Margin = new Padding(3, 4, 3, 4);
            dgvServicios.Name = "dgvServicios";
            dgvServicios.ReadOnly = true;
            dgvServicios.RowHeadersWidth = 51;
            dgvServicios.Size = new Size(784, 286);
            dgvServicios.TabIndex = 0;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(1398, 54);
            label2.TabIndex = 15;
            label2.Text = "SERVICIOS";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnAlta);
            groupBox1.Controls.Add(txtDescr);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(txtPrecio);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(21, 82);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(490, 486);
            groupBox1.TabIndex = 41;
            groupBox1.TabStop = false;
            groupBox1.Text = "Alta de servicio";
            // 
            // btnAlta
            // 
            btnAlta.BackColor = SystemColors.GradientInactiveCaption;
            btnAlta.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnAlta.Location = new Point(322, 404);
            btnAlta.Margin = new Padding(3, 2, 3, 2);
            btnAlta.Name = "btnAlta";
            btnAlta.Size = new Size(134, 42);
            btnAlta.TabIndex = 7;
            btnAlta.Text = "Dar de alta";
            btnAlta.UseVisualStyleBackColor = false;
            btnAlta.Click += btnAlta_Click;
            // 
            // txtDescr
            // 
            txtDescr.BackColor = SystemColors.GradientInactiveCaption;
            txtDescr.Location = new Point(34, 209);
            txtDescr.Margin = new Padding(3, 2, 3, 2);
            txtDescr.MaxLength = 200;
            txtDescr.Multiline = true;
            txtDescr.Name = "txtDescr";
            txtDescr.Size = new Size(422, 172);
            txtDescr.TabIndex = 6;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(34, 170);
            label5.Name = "label5";
            label5.Size = new Size(422, 28);
            label5.TabIndex = 12;
            label5.Text = "Descripción";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtNombre.Location = new Point(139, 46);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(317, 30);
            txtNombre.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(11, 40);
            label3.Name = "label3";
            label3.Size = new Size(92, 28);
            label3.TabIndex = 7;
            label3.Text = "Nombre:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(11, 105);
            label11.Name = "label11";
            label11.Size = new Size(73, 28);
            label11.TabIndex = 9;
            label11.Text = "Precio:";
            // 
            // txtPrecio
            // 
            txtPrecio.BackColor = SystemColors.GradientInactiveCaption;
            txtPrecio.Location = new Point(139, 107);
            txtPrecio.Margin = new Padding(3, 2, 3, 2);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(317, 30);
            txtPrecio.TabIndex = 1;
            txtPrecio.KeyPress += txtPrecio_KeyPress;
            // 
            // frmServicios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(1422, 753);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(btnVolver);
            Controls.Add(label1);
            Controls.Add(gbCartera);
            Name = "frmServicios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Servicios";
            FormClosed += frmServicios_FormClosed;
            Load += frmServicios_Load;
            gbCartera.ResumeLayout(false);
            gbCartera.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnVolver;
        private Label label1;
        private GroupBox gbCartera;
        private TextBox txtBuscarPorNumero;
        private Label label7;
        private Label label4;
        private TextBox txtBuscarPorNombre;
        private DataGridView dgvServicios;
        private Label label2;
        private Button btnEliminar;
        private Button btnModificar;
        private GroupBox groupBox1;
        private Button btnAlta;
        private TextBox txtDescr;
        private Label label5;
        private TextBox txtNombre;
        private Label label3;
        private Label label11;
        private TextBox txtPrecio;
    }
}