namespace L1_GUI.Forms.Principales.ClienteVIP
{
    partial class FrmMembresia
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
            gbCartera = new GroupBox();
            groupBox2 = new GroupBox();
            txtBuscarPorNombre = new TextBox();
            btnExtender = new Button();
            btnRevocar = new Button();
            dgvMembresia = new DataGridView();
            groupBox4 = new GroupBox();
            rbDES = new RadioButton();
            rbASC = new RadioButton();
            label2 = new Label();
            txtNombreCliente = new TextBox();
            btnAlta = new Button();
            label4 = new Label();
            txtNumeroCliente = new TextBox();
            btnBuscar = new Button();
            lblCumple = new Label();
            label3 = new Label();
            lblVencimiento = new Label();
            groupBox1 = new GroupBox();
            label1 = new Label();
            groupBox3 = new GroupBox();
            label7 = new Label();
            btnModificar = new Button();
            txtValor = new TextBox();
            label8 = new Label();
            gbCartera.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMembresia).BeginInit();
            groupBox4.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(1036, 673);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 44;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click_1;
            // 
            // gbCartera
            // 
            gbCartera.Controls.Add(groupBox2);
            gbCartera.Controls.Add(btnExtender);
            gbCartera.Controls.Add(btnRevocar);
            gbCartera.Controls.Add(dgvMembresia);
            gbCartera.Controls.Add(groupBox4);
            gbCartera.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbCartera.Location = new Point(578, 100);
            gbCartera.Margin = new Padding(3, 4, 3, 4);
            gbCartera.Name = "gbCartera";
            gbCartera.Padding = new Padding(3, 4, 3, 4);
            gbCartera.Size = new Size(616, 546);
            gbCartera.TabIndex = 46;
            gbCartera.TabStop = false;
            gbCartera.Text = "Membresías activas";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtBuscarPorNombre);
            groupBox2.Font = new Font("Segoe UI Semilight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(27, 46);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(244, 72);
            groupBox2.TabIndex = 46;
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
            txtBuscarPorNombre.TextChanged += txtBuscarPorNombre_TextChanged;
            // 
            // btnExtender
            // 
            btnExtender.BackColor = SystemColors.GradientInactiveCaption;
            btnExtender.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnExtender.Location = new Point(458, 412);
            btnExtender.Margin = new Padding(3, 4, 3, 4);
            btnExtender.Name = "btnExtender";
            btnExtender.Size = new Size(134, 42);
            btnExtender.TabIndex = 25;
            btnExtender.Text = "Renovar";
            btnExtender.UseVisualStyleBackColor = false;
            btnExtender.Click += btnExtender_Click;
            // 
            // btnRevocar
            // 
            btnRevocar.BackColor = SystemColors.GradientInactiveCaption;
            btnRevocar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnRevocar.Location = new Point(458, 478);
            btnRevocar.Margin = new Padding(3, 4, 3, 4);
            btnRevocar.Name = "btnRevocar";
            btnRevocar.Size = new Size(134, 42);
            btnRevocar.TabIndex = 12;
            btnRevocar.Text = "Finalizar";
            btnRevocar.UseVisualStyleBackColor = false;
            btnRevocar.Click += btnRevocar_Click;
            // 
            // dgvMembresia
            // 
            dgvMembresia.AllowUserToAddRows = false;
            dgvMembresia.AllowUserToDeleteRows = false;
            dgvMembresia.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvMembresia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMembresia.GridColor = SystemColors.InactiveCaption;
            dgvMembresia.Location = new Point(27, 133);
            dgvMembresia.Margin = new Padding(3, 4, 3, 4);
            dgvMembresia.Name = "dgvMembresia";
            dgvMembresia.ReadOnly = true;
            dgvMembresia.RowHeadersWidth = 51;
            dgvMembresia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembresia.Size = new Size(565, 262);
            dgvMembresia.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(rbDES);
            groupBox4.Controls.Add(rbASC);
            groupBox4.Font = new Font("Segoe UI Light", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(27, 402);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(348, 82);
            groupBox4.TabIndex = 49;
            groupBox4.TabStop = false;
            groupBox4.Text = "Ordenar por";
            // 
            // rbDES
            // 
            rbDES.AutoSize = true;
            rbDES.Location = new Point(212, 34);
            rbDES.Name = "rbDES";
            rbDES.Size = new Size(106, 27);
            rbDES.TabIndex = 48;
            rbDES.TabStop = true;
            rbDES.Text = "Fecha DES";
            rbDES.UseVisualStyleBackColor = true;
            rbDES.CheckedChanged += rbDES_CheckedChanged;
            // 
            // rbASC
            // 
            rbASC.AutoSize = true;
            rbASC.Location = new Point(36, 34);
            rbASC.Name = "rbASC";
            rbASC.Size = new Size(108, 27);
            rbASC.TabIndex = 47;
            rbASC.TabStop = true;
            rbASC.Text = "Fecha ASC";
            rbASC.UseVisualStyleBackColor = true;
            rbASC.CheckedChanged += rbASC_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 124);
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
            // btnAlta
            // 
            btnAlta.BackColor = SystemColors.GradientInactiveCaption;
            btnAlta.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnAlta.Location = new Point(330, 291);
            btnAlta.Margin = new Padding(3, 2, 3, 2);
            btnAlta.Name = "btnAlta";
            btnAlta.Size = new Size(134, 42);
            btnAlta.TabIndex = 5;
            btnAlta.Text = "Registrar";
            btnAlta.UseVisualStyleBackColor = false;
            btnAlta.Click += btnAlta_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(21, 61);
            label4.Name = "label4";
            label4.Size = new Size(80, 28);
            label4.TabIndex = 51;
            label4.Text = "Cliente:";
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
            // lblCumple
            // 
            lblCumple.AutoSize = true;
            lblCumple.Location = new Point(21, 539);
            lblCumple.Name = "lblCumple";
            lblCumple.Size = new Size(0, 23);
            lblCumple.TabIndex = 57;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(19, 209);
            label3.Name = "label3";
            label3.Size = new Size(195, 28);
            label3.TabIndex = 59;
            label3.Text = "Primer vencimiento:";
            // 
            // lblVencimiento
            // 
            lblVencimiento.AutoSize = true;
            lblVencimiento.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVencimiento.Location = new Point(220, 209);
            lblVencimiento.Name = "lblVencimiento";
            lblVencimiento.Size = new Size(0, 28);
            lblVencimiento.TabIndex = 60;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblVencimiento);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(lblCumple);
            groupBox1.Controls.Add(btnBuscar);
            groupBox1.Controls.Add(txtNumeroCliente);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnAlta);
            groupBox1.Controls.Add(txtNombreCliente);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 278);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(495, 368);
            groupBox1.TabIndex = 45;
            groupBox1.TabStop = false;
            groupBox1.Text = "Registrar cliente V.I.P.";
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(1182, 54);
            label1.TabIndex = 47;
            label1.Text = "MEMBRESÍAS V.I.P.";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(btnModificar);
            groupBox3.Controls.Add(txtValor);
            groupBox3.Controls.Add(label8);
            groupBox3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(18, 100);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(495, 145);
            groupBox3.TabIndex = 48;
            groupBox3.TabStop = false;
            groupBox3.Text = "Valor de la membresía";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(21, 538);
            label7.Name = "label7";
            label7.Size = new Size(0, 23);
            label7.TabIndex = 57;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = SystemColors.GradientInactiveCaption;
            btnModificar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnModificar.Location = new Point(314, 60);
            btnModificar.Margin = new Padding(3, 2, 3, 2);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(110, 37);
            btnModificar.TabIndex = 1;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // txtValor
            // 
            txtValor.BackColor = SystemColors.GradientInactiveCaption;
            txtValor.Enabled = false;
            txtValor.Location = new Point(141, 64);
            txtValor.Margin = new Padding(3, 2, 3, 2);
            txtValor.Name = "txtValor";
            txtValor.Size = new Size(167, 30);
            txtValor.TabIndex = 50;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(13, 64);
            label8.Name = "label8";
            label8.Size = new Size(122, 28);
            label8.TabIndex = 51;
            label8.Text = "Valor actual:";
            // 
            // FrmMembresia
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(1205, 753);
            Controls.Add(groupBox3);
            Controls.Add(label1);
            Controls.Add(btnVolver);
            Controls.Add(gbCartera);
            Controls.Add(groupBox1);
            Name = "FrmMembresia";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmMembresia";
            FormClosed += FrmMembresia_FormClosed;
            Load += FrmMembresia_Load;
            gbCartera.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMembresia).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnVolver;
        private GroupBox gbCartera;
        private Button btnRevocar;
        private DataGridView dgvMembresia;
        private Button btnExtender;
        private GroupBox groupBox2;
        private TextBox txtBuscarPorNombre;
        private Label label2;
        private TextBox txtNombreCliente;
        private Button btnAlta;
        private Label label4;
        private TextBox txtNumeroCliente;
        private Button btnBuscar;
        private Label lblCumple;
        private Label label3;
        private Label lblVencimiento;
        private GroupBox groupBox1;
        private Label label1;
        private GroupBox groupBox3;
        private Label label7;
        private Button btnModificar;
        private TextBox txtValor;
        private Label label8;
        private GroupBox groupBox4;
        private RadioButton rbDES;
        private RadioButton rbASC;
    }
}