namespace L1_GUI.Forms.Principales
{
    partial class FrmRegistrarTurno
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
            txtNombreCliente = new TextBox();
            label5 = new Label();
            txtWhatsApp = new TextBox();
            btnAlta = new Button();
            groupBox1 = new GroupBox();
            cmbEmpleada = new ComboBox();
            label10 = new Label();
            label9 = new Label();
            dtpHora = new DateTimePicker();
            dtpFecha = new DateTimePicker();
            label3 = new Label();
            lblCumple = new Label();
            cmbServicio = new ComboBox();
            label1 = new Label();
            label11 = new Label();
            txtPrecio = new TextBox();
            btnBuscar = new Button();
            txtNumeroCliente = new TextBox();
            label4 = new Label();
            gbCartera = new GroupBox();
            groupBox3 = new GroupBox();
            rbFecha = new RadioButton();
            rbServicio = new RadioButton();
            btnFinalizar = new Button();
            btnModificar = new Button();
            dgvTurnos = new DataGridView();
            btnVolver = new Button();
            label8 = new Label();
            groupBox2 = new GroupBox();
            txtBuscarPorNombre = new TextBox();
            groupBox4 = new GroupBox();
            txtBuscarPorServicio = new TextBox();
            groupBox1.SuspendLayout();
            gbCartera.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).BeginInit();
            groupBox2.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 125);
            label2.Name = "label2";
            label2.Size = new Size(92, 28);
            label2.TabIndex = 47;
            label2.Text = "Nombre:";
            // 
            // txtNombreCliente
            // 
            txtNombreCliente.BackColor = SystemColors.GradientInactiveCaption;
            txtNombreCliente.Enabled = false;
            txtNombreCliente.Location = new Point(139, 127);
            txtNombreCliente.Margin = new Padding(3, 2, 3, 2);
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.Size = new Size(325, 30);
            txtNombreCliente.TabIndex = 39;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(21, 192);
            label5.Name = "label5";
            label5.Size = new Size(111, 28);
            label5.TabIndex = 49;
            label5.Text = "WhatsApp:";
            // 
            // txtWhatsApp
            // 
            txtWhatsApp.BackColor = SystemColors.GradientInactiveCaption;
            txtWhatsApp.Enabled = false;
            txtWhatsApp.Location = new Point(138, 194);
            txtWhatsApp.Margin = new Padding(3, 2, 3, 2);
            txtWhatsApp.MaxLength = 20;
            txtWhatsApp.Name = "txtWhatsApp";
            txtWhatsApp.Size = new Size(326, 30);
            txtWhatsApp.TabIndex = 45;
            // 
            // btnAlta
            // 
            btnAlta.BackColor = SystemColors.GradientInactiveCaption;
            btnAlta.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnAlta.Location = new Point(330, 521);
            btnAlta.Margin = new Padding(3, 2, 3, 2);
            btnAlta.Name = "btnAlta";
            btnAlta.Size = new Size(134, 42);
            btnAlta.TabIndex = 5;
            btnAlta.Text = "Registrar turno";
            btnAlta.UseVisualStyleBackColor = false;
            btnAlta.Click += btnAlta_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbEmpleada);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(dtpHora);
            groupBox1.Controls.Add(dtpFecha);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(lblCumple);
            groupBox1.Controls.Add(cmbServicio);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(txtPrecio);
            groupBox1.Controls.Add(btnBuscar);
            groupBox1.Controls.Add(txtNumeroCliente);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnAlta);
            groupBox1.Controls.Add(txtWhatsApp);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtNombreCliente);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 93);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(495, 588);
            groupBox1.TabIndex = 42;
            groupBox1.TabStop = false;
            groupBox1.Text = "Alta de turno";
            // 
            // cmbEmpleada
            // 
            cmbEmpleada.BackColor = SystemColors.GradientInactiveCaption;
            cmbEmpleada.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmpleada.FormattingEnabled = true;
            cmbEmpleada.Location = new Point(138, 325);
            cmbEmpleada.Name = "cmbEmpleada";
            cmbEmpleada.Size = new Size(326, 31);
            cmbEmpleada.TabIndex = 61;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(21, 323);
            label10.Name = "label10";
            label10.Size = new Size(88, 28);
            label10.TabIndex = 62;
            label10.Text = "Atiende:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(309, 449);
            label9.Name = "label9";
            label9.Size = new Size(61, 28);
            label9.TabIndex = 60;
            label9.Text = "Hora:";
            // 
            // dtpHora
            // 
            dtpHora.Format = DateTimePickerFormat.Time;
            dtpHora.Location = new Point(376, 449);
            dtpHora.Name = "dtpHora";
            dtpHora.ShowUpDown = true;
            dtpHora.Size = new Size(88, 30);
            dtpHora.TabIndex = 4;
            dtpHora.ValueChanged += dtpHora_ValueChanged;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(139, 449);
            dtpFecha.MinDate = new DateTime(2025, 9, 30, 0, 0, 0, 0);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(149, 30);
            dtpFecha.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(21, 449);
            label3.Name = "label3";
            label3.Size = new Size(69, 28);
            label3.TabIndex = 59;
            label3.Text = "Fecha:";
            // 
            // lblCumple
            // 
            lblCumple.AutoSize = true;
            lblCumple.Location = new Point(21, 540);
            lblCumple.Name = "lblCumple";
            lblCumple.Size = new Size(0, 23);
            lblCumple.TabIndex = 57;
            // 
            // cmbServicio
            // 
            cmbServicio.BackColor = SystemColors.GradientInactiveCaption;
            cmbServicio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbServicio.FormattingEnabled = true;
            cmbServicio.Location = new Point(138, 264);
            cmbServicio.Name = "cmbServicio";
            cmbServicio.Size = new Size(326, 31);
            cmbServicio.TabIndex = 2;
            cmbServicio.SelectedValueChanged += cmbServicio_SelectedValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 262);
            label1.Name = "label1";
            label1.Size = new Size(88, 28);
            label1.TabIndex = 56;
            label1.Text = "Servicio:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(21, 387);
            label11.Name = "label11";
            label11.Size = new Size(73, 28);
            label11.TabIndex = 55;
            label11.Text = "Precio:";
            // 
            // txtPrecio
            // 
            txtPrecio.BackColor = SystemColors.GradientInactiveCaption;
            txtPrecio.Enabled = false;
            txtPrecio.Location = new Point(138, 389);
            txtPrecio.Margin = new Padding(3, 2, 3, 2);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(328, 30);
            txtPrecio.TabIndex = 54;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = SystemColors.GradientInactiveCaption;
            btnBuscar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnBuscar.Location = new Point(281, 60);
            btnBuscar.Margin = new Padding(3, 2, 3, 2);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(110, 37);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtNumeroCliente
            // 
            txtNumeroCliente.BackColor = SystemColors.GradientInactiveCaption;
            txtNumeroCliente.Enabled = false;
            txtNumeroCliente.Location = new Point(139, 64);
            txtNumeroCliente.Margin = new Padding(3, 2, 3, 2);
            txtNumeroCliente.Name = "txtNumeroCliente";
            txtNumeroCliente.Size = new Size(120, 30);
            txtNumeroCliente.TabIndex = 50;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(21, 62);
            label4.Name = "label4";
            label4.Size = new Size(80, 28);
            label4.TabIndex = 51;
            label4.Text = "Cliente:";
            // 
            // gbCartera
            // 
            gbCartera.Controls.Add(groupBox4);
            gbCartera.Controls.Add(groupBox2);
            gbCartera.Controls.Add(groupBox3);
            gbCartera.Controls.Add(btnFinalizar);
            gbCartera.Controls.Add(btnModificar);
            gbCartera.Controls.Add(dgvTurnos);
            gbCartera.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbCartera.Location = new Point(578, 93);
            gbCartera.Margin = new Padding(3, 4, 3, 4);
            gbCartera.Name = "gbCartera";
            gbCartera.Padding = new Padding(3, 4, 3, 4);
            gbCartera.Size = new Size(832, 588);
            gbCartera.TabIndex = 43;
            gbCartera.TabStop = false;
            gbCartera.Text = "Turnos registrados";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(rbFecha);
            groupBox3.Controls.Add(rbServicio);
            groupBox3.Location = new Point(27, 436);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(379, 81);
            groupBox3.TabIndex = 44;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ordenar por";
            // 
            // rbFecha
            // 
            rbFecha.AutoSize = true;
            rbFecha.Location = new Point(48, 34);
            rbFecha.Margin = new Padding(3, 4, 3, 4);
            rbFecha.Name = "rbFecha";
            rbFecha.Size = new Size(76, 27);
            rbFecha.TabIndex = 8;
            rbFecha.TabStop = true;
            rbFecha.Text = "Fecha";
            rbFecha.UseVisualStyleBackColor = true;
            rbFecha.CheckedChanged += rbFecha_CheckedChanged;
            // 
            // rbServicio
            // 
            rbServicio.AutoSize = true;
            rbServicio.Location = new Point(245, 34);
            rbServicio.Margin = new Padding(3, 4, 3, 4);
            rbServicio.Name = "rbServicio";
            rbServicio.Size = new Size(91, 27);
            rbServicio.TabIndex = 9;
            rbServicio.TabStop = true;
            rbServicio.Text = "Servicio";
            rbServicio.UseVisualStyleBackColor = true;
            rbServicio.CheckedChanged += rbServicio_CheckedChanged;
            // 
            // btnFinalizar
            // 
            btnFinalizar.BackColor = SystemColors.GradientInactiveCaption;
            btnFinalizar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnFinalizar.Location = new Point(476, 462);
            btnFinalizar.Margin = new Padding(3, 4, 3, 4);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(134, 42);
            btnFinalizar.TabIndex = 12;
            btnFinalizar.Text = "Finalizar";
            btnFinalizar.UseVisualStyleBackColor = false;
            btnFinalizar.Click += btnFinalizar_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = SystemColors.GradientInactiveCaption;
            btnModificar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnModificar.Location = new Point(677, 462);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(134, 42);
            btnModificar.TabIndex = 11;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // dgvTurnos
            // 
            dgvTurnos.AllowUserToAddRows = false;
            dgvTurnos.AllowUserToDeleteRows = false;
            dgvTurnos.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvTurnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTurnos.GridColor = SystemColors.InactiveCaption;
            dgvTurnos.Location = new Point(27, 140);
            dgvTurnos.Margin = new Padding(3, 4, 3, 4);
            dgvTurnos.Name = "dgvTurnos";
            dgvTurnos.ReadOnly = true;
            dgvTurnos.RowHeadersWidth = 51;
            dgvTurnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTurnos.Size = new Size(784, 286);
            dgvTurnos.TabIndex = 0;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(1255, 689);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 13;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 9);
            label8.Name = "label8";
            label8.Size = new Size(1398, 54);
            label8.TabIndex = 44;
            label8.Text = "GESTIONAR TURNOS";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtBuscarPorNombre);
            groupBox2.Font = new Font("Segoe UI Semilight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(27, 61);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(244, 72);
            groupBox2.TabIndex = 45;
            groupBox2.TabStop = false;
            groupBox2.Text = "Buscar por cliente";
            // 
            // txtBuscarPorNombre
            // 
            txtBuscarPorNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscarPorNombre.Location = new Point(19, 26);
            txtBuscarPorNombre.Margin = new Padding(3, 2, 3, 2);
            txtBuscarPorNombre.Name = "txtBuscarPorNombre";
            txtBuscarPorNombre.Size = new Size(209, 30);
            txtBuscarPorNombre.TabIndex = 8;
            txtBuscarPorNombre.TextChanged += txtBuscarPorNombre_TextChanged_1;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtBuscarPorServicio);
            groupBox4.Font = new Font("Segoe UI Semilight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(567, 61);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(244, 72);
            groupBox4.TabIndex = 46;
            groupBox4.TabStop = false;
            groupBox4.Text = "Buscar por servicio";
            // 
            // txtBuscarPorServicio
            // 
            txtBuscarPorServicio.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscarPorServicio.Location = new Point(19, 26);
            txtBuscarPorServicio.Margin = new Padding(3, 2, 3, 2);
            txtBuscarPorServicio.Name = "txtBuscarPorServicio";
            txtBuscarPorServicio.Size = new Size(209, 30);
            txtBuscarPorServicio.TabIndex = 8;
            txtBuscarPorServicio.TextChanged += txtBuscarPorServicio_TextChanged_1;
            // 
            // FrmRegistrarTurno
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(1422, 753);
            Controls.Add(label8);
            Controls.Add(btnVolver);
            Controls.Add(gbCartera);
            Controls.Add(groupBox1);
            Name = "FrmRegistrarTurno";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmRegistrarTurno";
            FormClosed += FrmRegistrarTurno_FormClosed;
            Load += FrmRegistrarTurno_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            gbCartera.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label2;
        private TextBox txtNombreCliente;
        private Label label5;
        private TextBox txtWhatsApp;
        private Button btnAlta;
        private GroupBox groupBox1;
        private Label lblCumple;
        private ComboBox cmbServicio;
        private Label label1;
        private Label label11;
        private TextBox txtPrecio;
        private Button btnBuscar;
        private TextBox txtNumeroCliente;
        private Label label4;
        private Label label3;
        private GroupBox gbCartera;
        private Button btnFinalizar;
        private Button btnModificar;
        private DataGridView dgvTurnos;
        private Button btnVolver;
        private GroupBox groupBox3;
        private RadioButton rbFecha;
        private RadioButton rbServicio;
        private Label label8;
        private DateTimePicker dtpHora;
        private DateTimePicker dtpFecha;
        private Label label9;
        private ComboBox cmbEmpleada;
        private Label label10;
        private GroupBox groupBox4;
        private TextBox txtBuscarPorServicio;
        private GroupBox groupBox2;
        private TextBox txtBuscarPorNombre;
    }
}