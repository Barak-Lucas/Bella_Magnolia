namespace L1_GUI.Forms.Pop_Ups.Cobros
{
    partial class FrmHistorialSeñas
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
            groupBox1 = new GroupBox();
            groupBox4 = new GroupBox();
            txtBuscarPorFactura = new TextBox();
            groupBox3 = new GroupBox();
            txtBuscarPorNombre = new TextBox();
            groupBox2 = new GroupBox();
            rbFecha = new RadioButton();
            rbFechasDESC = new RadioButton();
            btnLimpiarSeleccion = new Button();
            dgvFacturas = new DataGridView();
            btnVolver = new Button();
            groupBox1.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).BeginInit();
            SuspendLayout();
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 9);
            label8.Name = "label8";
            label8.Size = new Size(821, 54);
            label8.TabIndex = 61;
            label8.Text = "HISTORIAL DE COBROS [SEÑAS]";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox4);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(btnLimpiarSeleccion);
            groupBox1.Controls.Add(dgvFacturas);
            groupBox1.Location = new Point(13, 99);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(820, 557);
            groupBox1.TabIndex = 62;
            groupBox1.TabStop = false;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtBuscarPorFactura);
            groupBox4.Font = new Font("Segoe UI Semilight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(540, 49);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(242, 72);
            groupBox4.TabIndex = 52;
            groupBox4.TabStop = false;
            groupBox4.Text = "Buscar factura";
            // 
            // txtBuscarPorFactura
            // 
            txtBuscarPorFactura.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscarPorFactura.Location = new Point(29, 28);
            txtBuscarPorFactura.Margin = new Padding(3, 4, 3, 4);
            txtBuscarPorFactura.Name = "txtBuscarPorFactura";
            txtBuscarPorFactura.Size = new Size(182, 30);
            txtBuscarPorFactura.TabIndex = 48;
            txtBuscarPorFactura.TextChanged += txtBuscarPorFactura_TextChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtBuscarPorNombre);
            groupBox3.Font = new Font("Segoe UI Semilight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(36, 47);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(244, 72);
            groupBox3.TabIndex = 51;
            groupBox3.TabStop = false;
            groupBox3.Text = "Buscar por cliente";
            // 
            // txtBuscarPorNombre
            // 
            txtBuscarPorNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscarPorNombre.Location = new Point(27, 30);
            txtBuscarPorNombre.Margin = new Padding(3, 4, 3, 4);
            txtBuscarPorNombre.Name = "txtBuscarPorNombre";
            txtBuscarPorNombre.Size = new Size(182, 30);
            txtBuscarPorNombre.TabIndex = 47;
            txtBuscarPorNombre.TextChanged += txtBuscarPorNombre_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rbFecha);
            groupBox2.Controls.Add(rbFechasDESC);
            groupBox2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(22, 421);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(426, 88);
            groupBox2.TabIndex = 50;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ordenar";
            // 
            // rbFecha
            // 
            rbFecha.AutoSize = true;
            rbFecha.Location = new Point(23, 35);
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
            rbFechasDESC.Location = new Point(272, 35);
            rbFechasDESC.Margin = new Padding(3, 4, 3, 4);
            rbFechasDESC.Name = "rbFechasDESC";
            rbFechasDESC.Size = new Size(122, 27);
            rbFechasDESC.TabIndex = 9;
            rbFechasDESC.TabStop = true;
            rbFechasDESC.Text = "Fecha DESC";
            rbFechasDESC.UseVisualStyleBackColor = true;
            rbFechasDESC.CheckedChanged += rbFechasDESC_CheckedChanged;
            // 
            // btnLimpiarSeleccion
            // 
            btnLimpiarSeleccion.BackColor = SystemColors.GradientInactiveCaption;
            btnLimpiarSeleccion.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnLimpiarSeleccion.Location = new Point(670, 448);
            btnLimpiarSeleccion.Margin = new Padding(3, 4, 3, 4);
            btnLimpiarSeleccion.Name = "btnLimpiarSeleccion";
            btnLimpiarSeleccion.Size = new Size(134, 43);
            btnLimpiarSeleccion.TabIndex = 17;
            btnLimpiarSeleccion.Text = "Reimprimir";
            btnLimpiarSeleccion.UseVisualStyleBackColor = false;
            btnLimpiarSeleccion.Click += btnReimprimir_Click;
            // 
            // dgvFacturas
            // 
            dgvFacturas.AllowUserToAddRows = false;
            dgvFacturas.AllowUserToDeleteRows = false;
            dgvFacturas.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvFacturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFacturas.GridColor = SystemColors.InactiveCaption;
            dgvFacturas.Location = new Point(22, 128);
            dgvFacturas.Margin = new Padding(3, 4, 3, 4);
            dgvFacturas.Name = "dgvFacturas";
            dgvFacturas.ReadOnly = true;
            dgvFacturas.RowHeadersWidth = 51;
            dgvFacturas.Size = new Size(782, 286);
            dgvFacturas.TabIndex = 13;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(683, 682);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 63;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // FrmHistorialSeñas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(845, 753);
            Controls.Add(btnVolver);
            Controls.Add(groupBox1);
            Controls.Add(label8);
            Name = "FrmHistorialSeñas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cobros de señas";
            FormClosed += FrmHistorialSeñas_FormClosed;
            Load += FrmHistorialSeñas_Load;
            groupBox1.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label label8;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private RadioButton rbFecha;
        private RadioButton rbFechasDESC;
        private Button btnLimpiarSeleccion;
        private DataGridView dgvFacturas;
        private Button btnVolver;
        private GroupBox groupBox4;
        private GroupBox groupBox3;
        private TextBox txtBuscarPorNombre;
        private TextBox txtBuscarPorFactura;
    }
}