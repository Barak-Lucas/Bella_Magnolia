namespace L1_GUI.Forms.Pop_Ups.Modificadores
{
    partial class FrmModificarTurno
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
            groupBox1 = new GroupBox();
            lblCumple = new Label();
            label8 = new Label();
            cmbEmpleada = new ComboBox();
            label10 = new Label();
            label9 = new Label();
            dtpHora = new DateTimePicker();
            dtpFecha = new DateTimePicker();
            label3 = new Label();
            cmbServicio = new ComboBox();
            label1 = new Label();
            label11 = new Label();
            txtPrecio = new TextBox();
            btnBuscar = new Button();
            txtNumeroCliente = new TextBox();
            label4 = new Label();
            btnAlta = new Button();
            txtWhatsApp = new TextBox();
            label5 = new Label();
            txtNombreCliente = new TextBox();
            label2 = new Label();
            btnVolver = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbEmpleada);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(dtpHora);
            groupBox1.Controls.Add(dtpFecha);
            groupBox1.Controls.Add(label3);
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
            groupBox1.Controls.Add(lblCumple);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 65);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(557, 594);
            groupBox1.TabIndex = 43;
            groupBox1.TabStop = false;
            // 
            // lblCumple
            // 
            lblCumple.AutoSize = true;
            lblCumple.Location = new Point(21, 539);
            lblCumple.Name = "lblCumple";
            lblCumple.Size = new Size(0, 23);
            lblCumple.TabIndex = 57;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 9);
            label8.Name = "label8";
            label8.Size = new Size(557, 54);
            label8.TabIndex = 45;
            label8.Text = "MODIFICANDO TURNO";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbEmpleada
            // 
            cmbEmpleada.BackColor = SystemColors.GradientInactiveCaption;
            cmbEmpleada.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmpleada.FormattingEnabled = true;
            cmbEmpleada.Location = new Point(167, 318);
            cmbEmpleada.Name = "cmbEmpleada";
            cmbEmpleada.Size = new Size(326, 31);
            cmbEmpleada.TabIndex = 79;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(50, 316);
            label10.Name = "label10";
            label10.Size = new Size(88, 28);
            label10.TabIndex = 80;
            label10.Text = "Atiende:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(338, 442);
            label9.Name = "label9";
            label9.Size = new Size(61, 28);
            label9.TabIndex = 78;
            label9.Text = "Hora:";
            // 
            // dtpHora
            // 
            dtpHora.Format = DateTimePickerFormat.Time;
            dtpHora.Location = new Point(405, 442);
            dtpHora.Name = "dtpHora";
            dtpHora.ShowUpDown = true;
            dtpHora.Size = new Size(88, 30);
            dtpHora.TabIndex = 66;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(168, 442);
            dtpFecha.MinDate = new DateTime(2025, 9, 30, 0, 0, 0, 0);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(149, 30);
            dtpFecha.TabIndex = 65;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(50, 442);
            label3.Name = "label3";
            label3.Size = new Size(69, 28);
            label3.TabIndex = 77;
            label3.Text = "Fecha:";
            // 
            // cmbServicio
            // 
            cmbServicio.BackColor = SystemColors.GradientInactiveCaption;
            cmbServicio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbServicio.FormattingEnabled = true;
            cmbServicio.Location = new Point(167, 257);
            cmbServicio.Name = "cmbServicio";
            cmbServicio.Size = new Size(326, 31);
            cmbServicio.TabIndex = 64;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(50, 255);
            label1.Name = "label1";
            label1.Size = new Size(88, 28);
            label1.TabIndex = 76;
            label1.Text = "Servicio:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(50, 380);
            label11.Name = "label11";
            label11.Size = new Size(73, 28);
            label11.TabIndex = 75;
            label11.Text = "Precio:";
            // 
            // txtPrecio
            // 
            txtPrecio.BackColor = SystemColors.GradientInactiveCaption;
            txtPrecio.Enabled = false;
            txtPrecio.Location = new Point(167, 382);
            txtPrecio.Margin = new Padding(3, 2, 3, 2);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(328, 30);
            txtPrecio.TabIndex = 74;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = SystemColors.GradientInactiveCaption;
            btnBuscar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnBuscar.Location = new Point(310, 53);
            btnBuscar.Margin = new Padding(3, 2, 3, 2);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(110, 37);
            btnBuscar.TabIndex = 63;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // txtNumeroCliente
            // 
            txtNumeroCliente.BackColor = SystemColors.GradientInactiveCaption;
            txtNumeroCliente.Enabled = false;
            txtNumeroCliente.Location = new Point(168, 57);
            txtNumeroCliente.Margin = new Padding(3, 2, 3, 2);
            txtNumeroCliente.Name = "txtNumeroCliente";
            txtNumeroCliente.Size = new Size(120, 30);
            txtNumeroCliente.TabIndex = 72;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(50, 55);
            label4.Name = "label4";
            label4.Size = new Size(80, 28);
            label4.TabIndex = 73;
            label4.Text = "Cliente:";
            // 
            // btnAlta
            // 
            btnAlta.BackColor = SystemColors.GradientInactiveCaption;
            btnAlta.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnAlta.Location = new Point(361, 523);
            btnAlta.Margin = new Padding(3, 2, 3, 2);
            btnAlta.Name = "btnAlta";
            btnAlta.Size = new Size(134, 42);
            btnAlta.TabIndex = 67;
            btnAlta.Text = "Registrar turno";
            btnAlta.UseVisualStyleBackColor = false;
            // 
            // txtWhatsApp
            // 
            txtWhatsApp.BackColor = SystemColors.GradientInactiveCaption;
            txtWhatsApp.Enabled = false;
            txtWhatsApp.Location = new Point(167, 187);
            txtWhatsApp.Margin = new Padding(3, 2, 3, 2);
            txtWhatsApp.MaxLength = 20;
            txtWhatsApp.Name = "txtWhatsApp";
            txtWhatsApp.Size = new Size(326, 30);
            txtWhatsApp.TabIndex = 69;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(50, 185);
            label5.Name = "label5";
            label5.Size = new Size(111, 28);
            label5.TabIndex = 71;
            label5.Text = "WhatsApp:";
            // 
            // txtNombreCliente
            // 
            txtNombreCliente.BackColor = SystemColors.GradientInactiveCaption;
            txtNombreCliente.Enabled = false;
            txtNombreCliente.Location = new Point(168, 120);
            txtNombreCliente.Margin = new Padding(3, 2, 3, 2);
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.Size = new Size(325, 30);
            txtNombreCliente.TabIndex = 68;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(50, 118);
            label2.Name = "label2";
            label2.Size = new Size(92, 28);
            label2.TabIndex = 70;
            label2.Text = "Nombre:";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(373, 682);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 46;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // FrmModificarTurno
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(582, 753);
            Controls.Add(btnVolver);
            Controls.Add(label8);
            Controls.Add(groupBox1);
            Name = "FrmModificarTurno";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmModificarTurno";
            Load += FrmModificarTurno_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label lblCumple;
        private Label label8;
        private ComboBox cmbEmpleada;
        private Label label10;
        private Label label9;
        private DateTimePicker dtpHora;
        private DateTimePicker dtpFecha;
        private Label label3;
        private ComboBox cmbServicio;
        private Label label1;
        private Label label11;
        private TextBox txtPrecio;
        private Button btnBuscar;
        private TextBox txtNumeroCliente;
        private Label label4;
        private Button btnAlta;
        private TextBox txtWhatsApp;
        private Label label5;
        private TextBox txtNombreCliente;
        private Label label2;
        private Button btnVolver;
    }
}