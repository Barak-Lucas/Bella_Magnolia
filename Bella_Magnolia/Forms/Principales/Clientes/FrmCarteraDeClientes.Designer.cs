namespace L1_GUI.Forms.Principales
{
    partial class FrmCarteraDeClientes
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
            dgvCartera = new DataGridView();
            label1 = new Label();
            gbCartera = new GroupBox();
            groupBox4 = new GroupBox();
            txtBuscarPorNombre = new TextBox();
            groupBox3 = new GroupBox();
            rbVIP = new RadioButton();
            rbCantidadServicios = new RadioButton();
            rbMejorAsistencia = new RadioButton();
            btnVolver = new Button();
            groupBox2 = new GroupBox();
            dgvHistorial = new DataGridView();
            label3 = new Label();
            label2 = new Label();
            label6 = new Label();
            label8 = new Label();
            groupBox1 = new GroupBox();
            lblAsist = new Label();
            label5 = new Label();
            lblProx = new Label();
            lblUlt = new Label();
            lblTotal = new Label();
            lblNombre = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCartera).BeginInit();
            gbCartera.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCartera
            // 
            dgvCartera.AllowUserToAddRows = false;
            dgvCartera.AllowUserToDeleteRows = false;
            dgvCartera.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvCartera.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCartera.GridColor = SystemColors.InactiveCaption;
            dgvCartera.Location = new Point(27, 109);
            dgvCartera.Margin = new Padding(3, 4, 3, 4);
            dgvCartera.Name = "dgvCartera";
            dgvCartera.ReadOnly = true;
            dgvCartera.RowHeadersWidth = 51;
            dgvCartera.Size = new Size(764, 361);
            dgvCartera.TabIndex = 0;
            dgvCartera.RowEnter += dgvCartera_RowEnter;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(11, 9);
            label1.Name = "label1";
            label1.Size = new Size(1398, 54);
            label1.TabIndex = 1;
            label1.Text = "CARTERA DE CLIENTES";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbCartera
            // 
            gbCartera.Controls.Add(groupBox4);
            gbCartera.Controls.Add(dgvCartera);
            gbCartera.Controls.Add(groupBox3);
            gbCartera.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbCartera.Location = new Point(11, 82);
            gbCartera.Margin = new Padding(3, 4, 3, 4);
            gbCartera.Name = "gbCartera";
            gbCartera.Padding = new Padding(3, 4, 3, 4);
            gbCartera.Size = new Size(811, 578);
            gbCartera.TabIndex = 2;
            gbCartera.TabStop = false;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtBuscarPorNombre);
            groupBox4.Font = new Font("Segoe UI Semilight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(27, 30);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(244, 72);
            groupBox4.TabIndex = 47;
            groupBox4.TabStop = false;
            groupBox4.Text = "Buscar por cliente";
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
            // groupBox3
            // 
            groupBox3.Controls.Add(rbVIP);
            groupBox3.Controls.Add(rbCantidadServicios);
            groupBox3.Controls.Add(rbMejorAsistencia);
            groupBox3.Location = new Point(27, 477);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(764, 84);
            groupBox3.TabIndex = 26;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ordenar por";
            // 
            // rbVIP
            // 
            rbVIP.AutoSize = true;
            rbVIP.Location = new Point(531, 35);
            rbVIP.Margin = new Padding(3, 4, 3, 4);
            rbVIP.Name = "rbVIP";
            rbVIP.Size = new Size(146, 27);
            rbVIP.TabIndex = 6;
            rbVIP.TabStop = true;
            rbVIP.Text = "Miembros V.I.P.";
            rbVIP.UseVisualStyleBackColor = true;
            rbVIP.CheckedChanged += rbVIP_CheckedChanged;
            // 
            // rbCantidadServicios
            // 
            rbCantidadServicios.AutoSize = true;
            rbCantidadServicios.Location = new Point(277, 35);
            rbCantidadServicios.Margin = new Padding(3, 4, 3, 4);
            rbCantidadServicios.Name = "rbCantidadServicios";
            rbCantidadServicios.Size = new Size(194, 27);
            rbCantidadServicios.TabIndex = 5;
            rbCantidadServicios.TabStop = true;
            rbCantidadServicios.Text = "Cantidad de servicios";
            rbCantidadServicios.UseVisualStyleBackColor = true;
            rbCantidadServicios.CheckedChanged += rbCantidadServicios_CheckedChanged;
            // 
            // rbMejorAsistencia
            // 
            rbMejorAsistencia.AutoSize = true;
            rbMejorAsistencia.Location = new Point(46, 35);
            rbMejorAsistencia.Margin = new Padding(3, 4, 3, 4);
            rbMejorAsistencia.Name = "rbMejorAsistencia";
            rbMejorAsistencia.Size = new Size(154, 27);
            rbMejorAsistencia.TabIndex = 3;
            rbMejorAsistencia.TabStop = true;
            rbMejorAsistencia.Text = "Mejor asistencia";
            rbMejorAsistencia.UseVisualStyleBackColor = true;
            rbMejorAsistencia.CheckedChanged += rbMejorAsistencia_CheckedChanged;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(1255, 679);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 11;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvHistorial);
            groupBox2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(856, 384);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(553, 276);
            groupBox2.TabIndex = 12;
            groupBox2.TabStop = false;
            groupBox2.Text = "Historial de servicios";
            // 
            // dgvHistorial
            // 
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorial.GridColor = SystemColors.InactiveCaption;
            dgvHistorial.Location = new Point(14, 41);
            dgvHistorial.Margin = new Padding(3, 4, 3, 4);
            dgvHistorial.Name = "dgvHistorial";
            dgvHistorial.ReadOnly = true;
            dgvHistorial.RowHeadersWidth = 51;
            dgvHistorial.Size = new Size(519, 188);
            dgvHistorial.TabIndex = 13;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(14, 187);
            label3.Name = "label3";
            label3.Size = new Size(153, 28);
            label3.TabIndex = 9;
            label3.Text = "Ultimo servicio:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(14, 37);
            label2.Name = "label2";
            label2.Size = new Size(92, 28);
            label2.TabIndex = 7;
            label2.Text = "Nombre:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(14, 137);
            label6.Name = "label6";
            label6.Size = new Size(144, 28);
            label6.TabIndex = 15;
            label6.Text = "Total servicios:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(14, 237);
            label8.Name = "label8";
            label8.Size = new Size(149, 28);
            label8.TabIndex = 18;
            label8.Text = "Próximo turno:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblAsist);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(lblProx);
            groupBox1.Controls.Add(lblUlt);
            groupBox1.Controls.Add(lblTotal);
            groupBox1.Controls.Add(lblNombre);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(856, 82);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(553, 285);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Información personal";
            // 
            // lblAsist
            // 
            lblAsist.AutoSize = true;
            lblAsist.Location = new Point(173, 92);
            lblAsist.Name = "lblAsist";
            lblAsist.Size = new Size(0, 23);
            lblAsist.TabIndex = 25;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(14, 87);
            label5.Name = "label5";
            label5.Size = new Size(107, 28);
            label5.TabIndex = 24;
            label5.Text = "Asistencia:";
            // 
            // lblProx
            // 
            lblProx.AutoSize = true;
            lblProx.Location = new Point(173, 242);
            lblProx.Name = "lblProx";
            lblProx.Size = new Size(0, 23);
            lblProx.TabIndex = 23;
            // 
            // lblUlt
            // 
            lblUlt.AutoSize = true;
            lblUlt.Location = new Point(173, 192);
            lblUlt.Name = "lblUlt";
            lblUlt.Size = new Size(0, 23);
            lblUlt.TabIndex = 22;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(173, 142);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 23);
            lblTotal.TabIndex = 20;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(173, 42);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(0, 23);
            lblNombre.TabIndex = 19;
            // 
            // FrmCarteraDeClientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1422, 753);
            Controls.Add(groupBox2);
            Controls.Add(btnVolver);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(gbCartera);
            DoubleBuffered = true;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmCarteraDeClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cartera de clientes";
            FormClosed += FrmCarteraDeClientes_FormClosed;
            Load += FrmCarteraDeClientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCartera).EndInit();
            gbCartera.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCartera;
        private Label label1;
        private GroupBox gbCartera;
        private Button btnVolver;
        private GroupBox groupBox2;
        private RadioButton rbMejorAsistencia;
        private Label label3;
        private Label label2;
        private Label label6;
        private Label label8;
        private GroupBox groupBox1;
        private DataGridView dgvHistorial;
        private RadioButton rbCantidadServicios;
        private Label lblProx;
        private Label lblUlt;
        private Label lblTotal;
        private Label lblNombre;
        private Label lblAsist;
        private Label label5;
        private GroupBox groupBox3;
        private RadioButton rbVIP;
        private GroupBox groupBox4;
        private TextBox txtBuscarPorNombre;
    }
}