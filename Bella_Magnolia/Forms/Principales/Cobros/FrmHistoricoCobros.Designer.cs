namespace L1_GUI.Forms.Principales.Cobros
{
    partial class FrmHistoricoCobros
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
            label8 = new Label();
            btnVolver = new Button();
            groupBox1 = new GroupBox();
            btnSeñas = new Button();
            btnMembresias = new Button();
            groupBox2 = new GroupBox();
            rbImporte = new RadioButton();
            rbFecha = new RadioButton();
            rbFechasDESC = new RadioButton();
            txtBuscarPorFactura = new TextBox();
            btnLimpiarSeleccion = new Button();
            txtBuscarPorNombre = new TextBox();
            dgvFacturas = new DataGridView();
            groupBox4 = new GroupBox();
            groupBox3 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).BeginInit();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 9);
            label8.Name = "label8";
            label8.Size = new Size(958, 54);
            label8.TabIndex = 51;
            label8.Text = "HISTORIAL DE COBROS";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(812, 689);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 50;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox4);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(btnSeñas);
            groupBox1.Controls.Add(btnMembresias);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(btnLimpiarSeleccion);
            groupBox1.Controls.Add(dgvFacturas);
            groupBox1.Location = new Point(12, 86);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(956, 585);
            groupBox1.TabIndex = 52;
            groupBox1.TabStop = false;
            // 
            // btnSeñas
            // 
            btnSeñas.BackColor = SystemColors.GradientInactiveCaption;
            btnSeñas.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnSeñas.Location = new Point(35, 518);
            btnSeñas.Margin = new Padding(3, 4, 3, 4);
            btnSeñas.Name = "btnSeñas";
            btnSeñas.Size = new Size(134, 43);
            btnSeñas.TabIndex = 52;
            btnSeñas.Text = "Señas";
            btnSeñas.UseVisualStyleBackColor = false;
            btnSeñas.Click += btnSeñas_Click;
            // 
            // btnMembresias
            // 
            btnMembresias.BackColor = SystemColors.GradientInactiveCaption;
            btnMembresias.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnMembresias.Location = new Point(429, 518);
            btnMembresias.Margin = new Padding(3, 4, 3, 4);
            btnMembresias.Name = "btnMembresias";
            btnMembresias.Size = new Size(134, 43);
            btnMembresias.TabIndex = 51;
            btnMembresias.Text = "Membresías";
            btnMembresias.UseVisualStyleBackColor = false;
            btnMembresias.Click += btnMembresias_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rbImporte);
            groupBox2.Controls.Add(rbFecha);
            groupBox2.Controls.Add(rbFechasDESC);
            groupBox2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            groupBox2.Location = new Point(35, 413);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(899, 88);
            groupBox2.TabIndex = 50;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ordenar";
            // 
            // rbImporte
            // 
            rbImporte.AutoSize = true;
            rbImporte.Location = new Point(741, 34);
            rbImporte.Margin = new Padding(3, 4, 3, 4);
            rbImporte.Name = "rbImporte";
            rbImporte.Size = new Size(132, 27);
            rbImporte.TabIndex = 10;
            rbImporte.TabStop = true;
            rbImporte.Text = "Importe total";
            rbImporte.UseVisualStyleBackColor = true;
            rbImporte.CheckedChanged += rbImporte_CheckedChanged;
            // 
            // rbFecha
            // 
            rbFecha.AutoSize = true;
            rbFecha.Location = new Point(45, 34);
            rbFecha.Margin = new Padding(3, 4, 3, 4);
            rbFecha.Name = "rbFecha";
            rbFecha.Size = new Size(112, 27);
            rbFecha.TabIndex = 8;
            rbFecha.TabStop = true;
            rbFecha.Text = "Fecha ASC";
            rbFecha.UseVisualStyleBackColor = true;
            rbFecha.CheckedChanged += rbFecha_CheckedChanged;
            // 
            // rbFechasDESC
            // 
            rbFechasDESC.AutoSize = true;
            rbFechasDESC.Location = new Point(394, 34);
            rbFechasDESC.Margin = new Padding(3, 4, 3, 4);
            rbFechasDESC.Name = "rbFechasDESC";
            rbFechasDESC.Size = new Size(122, 27);
            rbFechasDESC.TabIndex = 9;
            rbFechasDESC.TabStop = true;
            rbFechasDESC.Text = "Fecha DESC";
            rbFechasDESC.UseVisualStyleBackColor = true;
            rbFechasDESC.CheckedChanged += rbFechasDESC_CheckedChanged;
            // 
            // txtBuscarPorFactura
            // 
            txtBuscarPorFactura.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscarPorFactura.Location = new Point(24, 31);
            txtBuscarPorFactura.Margin = new Padding(3, 4, 3, 4);
            txtBuscarPorFactura.Name = "txtBuscarPorFactura";
            txtBuscarPorFactura.Size = new Size(187, 30);
            txtBuscarPorFactura.TabIndex = 47;
            txtBuscarPorFactura.TextChanged += txtBuscarPorFactura_TextChanged;
            // 
            // btnLimpiarSeleccion
            // 
            btnLimpiarSeleccion.BackColor = SystemColors.GradientInactiveCaption;
            btnLimpiarSeleccion.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnLimpiarSeleccion.Location = new Point(800, 518);
            btnLimpiarSeleccion.Margin = new Padding(3, 4, 3, 4);
            btnLimpiarSeleccion.Name = "btnLimpiarSeleccion";
            btnLimpiarSeleccion.Size = new Size(134, 43);
            btnLimpiarSeleccion.TabIndex = 17;
            btnLimpiarSeleccion.Text = "Reimprimir";
            btnLimpiarSeleccion.UseVisualStyleBackColor = false;
            btnLimpiarSeleccion.Click += btnImprimir_Click;
            // 
            // txtBuscarPorNombre
            // 
            txtBuscarPorNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscarPorNombre.Location = new Point(19, 30);
            txtBuscarPorNombre.Margin = new Padding(3, 4, 3, 4);
            txtBuscarPorNombre.Name = "txtBuscarPorNombre";
            txtBuscarPorNombre.Size = new Size(182, 30);
            txtBuscarPorNombre.TabIndex = 46;
            txtBuscarPorNombre.TextChanged += txtBuscarPorNombre_TextChanged;
            // 
            // dgvFacturas
            // 
            dgvFacturas.AllowUserToAddRows = false;
            dgvFacturas.AllowUserToDeleteRows = false;
            dgvFacturas.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvFacturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFacturas.GridColor = SystemColors.InactiveCaption;
            dgvFacturas.Location = new Point(32, 109);
            dgvFacturas.Margin = new Padding(3, 4, 3, 4);
            dgvFacturas.Name = "dgvFacturas";
            dgvFacturas.ReadOnly = true;
            dgvFacturas.RowHeadersWidth = 51;
            dgvFacturas.Size = new Size(902, 286);
            dgvFacturas.TabIndex = 13;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtBuscarPorFactura);
            groupBox4.Font = new Font("Segoe UI Semilight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(679, 30);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(242, 72);
            groupBox4.TabIndex = 54;
            groupBox4.TabStop = false;
            groupBox4.Text = "Buscar factura";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtBuscarPorNombre);
            groupBox3.Font = new Font("Segoe UI Semilight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(57, 26);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(244, 72);
            groupBox3.TabIndex = 53;
            groupBox3.TabStop = false;
            groupBox3.Text = "Buscar por cliente";
            // 
            // FrmHistoricoCobros
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(982, 753);
            Controls.Add(label8);
            Controls.Add(btnVolver);
            Controls.Add(groupBox1);
            Name = "FrmHistoricoCobros";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmHistoricoCobros";
            FormClosed += FrmHistoricoCobros_FormClosed;
            Load += FrmHistoricoCobros_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label8;
        private Button btnVolver;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private RadioButton rbFecha;
        private RadioButton rbFechasDESC;
        private TextBox txtBuscarPorFactura;
        private Button btnLimpiarSeleccion;
        private TextBox txtBuscarPorNombre;
        private DataGridView dgvFacturas;
        private Button btnMembresias;
        private RadioButton rbImporte;
        private Button btnSeñas;
        private GroupBox groupBox4;
        private GroupBox groupBox3;
    }
}