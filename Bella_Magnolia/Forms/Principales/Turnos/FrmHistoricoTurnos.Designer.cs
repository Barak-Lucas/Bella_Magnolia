namespace L1_GUI.Forms.Principales.Turnos
{
    partial class FrmHistoricoTurnos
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
            groupBox2 = new GroupBox();
            rbServicio = new RadioButton();
            rbFecha = new RadioButton();
            rbFechasDESC = new RadioButton();
            txtBuscarPorServicio = new TextBox();
            label7 = new Label();
            btnLimpiarHistorial = new Button();
            btnLimpiarSeleccion = new Button();
            label6 = new Label();
            txtBuscarPorNombre = new TextBox();
            groupBox3 = new GroupBox();
            rbTodos = new RadioButton();
            rbAusente = new RadioButton();
            rbCobrado = new RadioButton();
            rbCancelado = new RadioButton();
            dgvTurnos = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).BeginInit();
            SuspendLayout();
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 9);
            label8.Name = "label8";
            label8.Size = new Size(958, 54);
            label8.TabIndex = 48;
            label8.Text = "HISTORIAL DE TURNOS";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(801, 679);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 47;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(txtBuscarPorServicio);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(btnLimpiarHistorial);
            groupBox1.Controls.Add(btnLimpiarSeleccion);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtBuscarPorNombre);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(dgvTurnos);
            groupBox1.Location = new Point(19, 86);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(945, 555);
            groupBox1.TabIndex = 49;
            groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rbServicio);
            groupBox2.Controls.Add(rbFecha);
            groupBox2.Controls.Add(rbFechasDESC);
            groupBox2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            groupBox2.Location = new Point(498, 379);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(425, 88);
            groupBox2.TabIndex = 50;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ordenar";
            // 
            // rbServicio
            // 
            rbServicio.AutoSize = true;
            rbServicio.Location = new Point(318, 34);
            rbServicio.Margin = new Padding(3, 4, 3, 4);
            rbServicio.Name = "rbServicio";
            rbServicio.Size = new Size(91, 27);
            rbServicio.TabIndex = 10;
            rbServicio.TabStop = true;
            rbServicio.Text = "Servicio";
            rbServicio.UseVisualStyleBackColor = true;
            rbServicio.CheckedChanged += rbServicio_CheckedChanged;
            // 
            // rbFecha
            // 
            rbFecha.AutoSize = true;
            rbFecha.Location = new Point(21, 34);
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
            rbFechasDESC.Location = new Point(162, 34);
            rbFechasDESC.Margin = new Padding(3, 4, 3, 4);
            rbFechasDESC.Name = "rbFechasDESC";
            rbFechasDESC.Size = new Size(122, 27);
            rbFechasDESC.TabIndex = 9;
            rbFechasDESC.TabStop = true;
            rbFechasDESC.Text = "Fecha DESC";
            rbFechasDESC.UseVisualStyleBackColor = true;
            rbFechasDESC.CheckedChanged += rbFechasDESC_CheckedChanged;
            // 
            // txtBuscarPorServicio
            // 
            txtBuscarPorServicio.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscarPorServicio.Location = new Point(812, 41);
            txtBuscarPorServicio.Margin = new Padding(3, 4, 3, 4);
            txtBuscarPorServicio.Name = "txtBuscarPorServicio";
            txtBuscarPorServicio.Size = new Size(111, 27);
            txtBuscarPorServicio.TabIndex = 47;
            txtBuscarPorServicio.TextChanged += txtBuscarPorServicio_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(618, 39);
            label7.Name = "label7";
            label7.Size = new Size(188, 28);
            label7.TabIndex = 49;
            label7.Text = "Buscar por servicio:";
            // 
            // btnLimpiarHistorial
            // 
            btnLimpiarHistorial.BackColor = SystemColors.GradientInactiveCaption;
            btnLimpiarHistorial.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnLimpiarHistorial.Location = new Point(772, 486);
            btnLimpiarHistorial.Margin = new Padding(3, 4, 3, 4);
            btnLimpiarHistorial.Name = "btnLimpiarHistorial";
            btnLimpiarHistorial.Size = new Size(151, 43);
            btnLimpiarHistorial.TabIndex = 16;
            btnLimpiarHistorial.Text = "Limpiar historial";
            btnLimpiarHistorial.UseVisualStyleBackColor = false;
            btnLimpiarHistorial.Click += btnLimpiarHistorial_Click;
            // 
            // btnLimpiarSeleccion
            // 
            btnLimpiarSeleccion.BackColor = SystemColors.GradientInactiveCaption;
            btnLimpiarSeleccion.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnLimpiarSeleccion.Location = new Point(498, 486);
            btnLimpiarSeleccion.Margin = new Padding(3, 4, 3, 4);
            btnLimpiarSeleccion.Name = "btnLimpiarSeleccion";
            btnLimpiarSeleccion.Size = new Size(151, 43);
            btnLimpiarSeleccion.TabIndex = 17;
            btnLimpiarSeleccion.Text = "Limpiar selección";
            btnLimpiarSeleccion.UseVisualStyleBackColor = false;
            btnLimpiarSeleccion.Click += btnLimpiarSeleccion_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(24, 37);
            label6.Name = "label6";
            label6.Size = new Size(179, 28);
            label6.TabIndex = 48;
            label6.Text = "Buscar por cliente:";
            // 
            // txtBuscarPorNombre
            // 
            txtBuscarPorNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscarPorNombre.Location = new Point(209, 39);
            txtBuscarPorNombre.Margin = new Padding(3, 4, 3, 4);
            txtBuscarPorNombre.Name = "txtBuscarPorNombre";
            txtBuscarPorNombre.Size = new Size(182, 27);
            txtBuscarPorNombre.TabIndex = 46;
            txtBuscarPorNombre.TextChanged += txtBuscarPorNombre_TextChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(rbTodos);
            groupBox3.Controls.Add(rbAusente);
            groupBox3.Controls.Add(rbCobrado);
            groupBox3.Controls.Add(rbCancelado);
            groupBox3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            groupBox3.Location = new Point(21, 379);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(471, 88);
            groupBox3.TabIndex = 45;
            groupBox3.TabStop = false;
            groupBox3.Text = "Filtrar";
            // 
            // rbTodos
            // 
            rbTodos.AutoSize = true;
            rbTodos.Location = new Point(377, 34);
            rbTodos.Margin = new Padding(3, 4, 3, 4);
            rbTodos.Name = "rbTodos";
            rbTodos.Size = new Size(75, 27);
            rbTodos.TabIndex = 11;
            rbTodos.TabStop = true;
            rbTodos.Text = "Todos";
            rbTodos.UseVisualStyleBackColor = true;
            rbTodos.CheckedChanged += rbTodos_CheckedChanged;
            // 
            // rbAusente
            // 
            rbAusente.AutoSize = true;
            rbAusente.Location = new Point(262, 34);
            rbAusente.Margin = new Padding(3, 4, 3, 4);
            rbAusente.Name = "rbAusente";
            rbAusente.Size = new Size(93, 27);
            rbAusente.TabIndex = 10;
            rbAusente.TabStop = true;
            rbAusente.Text = "Ausente";
            rbAusente.UseVisualStyleBackColor = true;
            rbAusente.CheckedChanged += rbAusente_CheckedChanged;
            // 
            // rbCobrado
            // 
            rbCobrado.AutoSize = true;
            rbCobrado.Location = new Point(20, 34);
            rbCobrado.Margin = new Padding(3, 4, 3, 4);
            rbCobrado.Name = "rbCobrado";
            rbCobrado.Size = new Size(97, 27);
            rbCobrado.TabIndex = 8;
            rbCobrado.TabStop = true;
            rbCobrado.Text = "Cobrado";
            rbCobrado.UseVisualStyleBackColor = true;
            rbCobrado.CheckedChanged += rbCobrado_CheckedChanged;
            // 
            // rbCancelado
            // 
            rbCancelado.AutoSize = true;
            rbCancelado.Location = new Point(132, 34);
            rbCancelado.Margin = new Padding(3, 4, 3, 4);
            rbCancelado.Name = "rbCancelado";
            rbCancelado.Size = new Size(111, 27);
            rbCancelado.TabIndex = 9;
            rbCancelado.TabStop = true;
            rbCancelado.Text = "Cancelado";
            rbCancelado.UseVisualStyleBackColor = true;
            rbCancelado.CheckedChanged += rbCancelado_CheckedChanged;
            // 
            // dgvTurnos
            // 
            dgvTurnos.AllowUserToAddRows = false;
            dgvTurnos.AllowUserToDeleteRows = false;
            dgvTurnos.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvTurnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTurnos.GridColor = SystemColors.InactiveCaption;
            dgvTurnos.Location = new Point(21, 75);
            dgvTurnos.Margin = new Padding(3, 4, 3, 4);
            dgvTurnos.Name = "dgvTurnos";
            dgvTurnos.ReadOnly = true;
            dgvTurnos.RowHeadersWidth = 51;
            dgvTurnos.Size = new Size(902, 286);
            dgvTurnos.TabIndex = 13;
            // 
            // FrmHistoricoTurnos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(982, 753);
            Controls.Add(label8);
            Controls.Add(btnVolver);
            Controls.Add(groupBox1);
            Name = "FrmHistoricoTurnos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmHistoricoTurnos";
            FormClosed += FrmHistoricoTurnos_FormClosed;
            Load += FrmHistoricoTurnos_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label8;
        private Button btnVolver;
        private GroupBox groupBox1;
        private Button btnLimpiarSeleccion;
        private Button btnLimpiarHistorial;
        private DataGridView dgvTurnos;
        private GroupBox groupBox3;
        private RadioButton rbAusente;
        private RadioButton rbCobrado;
        private RadioButton rbCancelado;
        private GroupBox groupBox2;
        private RadioButton rbFecha;
        private RadioButton rbFechasDESC;
        private TextBox txtBuscarPorServicio;
        private Label label7;
        private Label label6;
        private TextBox txtBuscarPorNombre;
        private RadioButton rbServicio;
        private RadioButton rbTodos;
    }
}