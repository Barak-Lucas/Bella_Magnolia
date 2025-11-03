namespace L1_GUI.Forms.Principales.Usuarios
{
    partial class FrmUsuarios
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
            gbCartera = new GroupBox();
            btnDarDeBaja = new Button();
            btnModif = new Button();
            btnDesbloquear = new Button();
            btnReactivar = new Button();
            btnBloquear = new Button();
            label6 = new Label();
            txtBuscarPorNombre = new TextBox();
            dgvUsuarios = new DataGridView();
            groupBox1 = new GroupBox();
            cmbRol = new ComboBox();
            btnDarDeAlta = new Button();
            txtContraseña2 = new TextBox();
            lblCumple = new Label();
            label1 = new Label();
            label4 = new Label();
            txtContraseña1 = new TextBox();
            label5 = new Label();
            txtNombreUsuario = new TextBox();
            label2 = new Label();
            btnVolver = new Button();
            label8 = new Label();
            gbCartera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // gbCartera
            // 
            gbCartera.Controls.Add(btnDarDeBaja);
            gbCartera.Controls.Add(btnModif);
            gbCartera.Controls.Add(btnDesbloquear);
            gbCartera.Controls.Add(btnReactivar);
            gbCartera.Controls.Add(btnBloquear);
            gbCartera.Controls.Add(label6);
            gbCartera.Controls.Add(txtBuscarPorNombre);
            gbCartera.Controls.Add(dgvUsuarios);
            gbCartera.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbCartera.Location = new Point(539, 89);
            gbCartera.Margin = new Padding(3, 4, 3, 4);
            gbCartera.Name = "gbCartera";
            gbCartera.Padding = new Padding(3, 4, 3, 4);
            gbCartera.Size = new Size(707, 462);
            gbCartera.TabIndex = 46;
            gbCartera.TabStop = false;
            gbCartera.Text = "Usuarios";
            // 
            // btnDarDeBaja
            // 
            btnDarDeBaja.BackColor = Color.IndianRed;
            btnDarDeBaja.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnDarDeBaja.Location = new Point(546, 182);
            btnDarDeBaja.Margin = new Padding(3, 4, 3, 4);
            btnDarDeBaja.Name = "btnDarDeBaja";
            btnDarDeBaja.Size = new Size(134, 42);
            btnDarDeBaja.TabIndex = 10;
            btnDarDeBaja.Text = "Dar de baja";
            btnDarDeBaja.UseVisualStyleBackColor = false;
            btnDarDeBaja.Click += btnDarDeBaja_Click;
            // 
            // btnModif
            // 
            btnModif.BackColor = SystemColors.GradientInactiveCaption;
            btnModif.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnModif.Location = new Point(27, 390);
            btnModif.Margin = new Padding(3, 4, 3, 4);
            btnModif.Name = "btnModif";
            btnModif.Size = new Size(134, 42);
            btnModif.TabIndex = 6;
            btnModif.Text = "Modificar";
            btnModif.UseVisualStyleBackColor = false;
            btnModif.Click += btnModif_Click;
            // 
            // btnDesbloquear
            // 
            btnDesbloquear.BackColor = SystemColors.GradientInactiveCaption;
            btnDesbloquear.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnDesbloquear.Location = new Point(207, 390);
            btnDesbloquear.Margin = new Padding(3, 4, 3, 4);
            btnDesbloquear.Name = "btnDesbloquear";
            btnDesbloquear.Size = new Size(134, 42);
            btnDesbloquear.TabIndex = 7;
            btnDesbloquear.Text = "Desbloquear";
            btnDesbloquear.UseVisualStyleBackColor = false;
            btnDesbloquear.Click += btnDesbloquear_Click;
            // 
            // btnReactivar
            // 
            btnReactivar.BackColor = SystemColors.GradientInactiveCaption;
            btnReactivar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnReactivar.Location = new Point(376, 390);
            btnReactivar.Margin = new Padding(3, 4, 3, 4);
            btnReactivar.Name = "btnReactivar";
            btnReactivar.Size = new Size(134, 42);
            btnReactivar.TabIndex = 8;
            btnReactivar.Text = "Reactivar";
            btnReactivar.UseVisualStyleBackColor = false;
            btnReactivar.Click += btnReactivar_Click;
            // 
            // btnBloquear
            // 
            btnBloquear.BackColor = Color.IndianRed;
            btnBloquear.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnBloquear.Location = new Point(546, 87);
            btnBloquear.Margin = new Padding(3, 4, 3, 4);
            btnBloquear.Name = "btnBloquear";
            btnBloquear.Size = new Size(134, 42);
            btnBloquear.TabIndex = 9;
            btnBloquear.Text = "Bloquear";
            btnBloquear.UseVisualStyleBackColor = false;
            btnBloquear.Click += btnBloquear_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(26, 47);
            label6.Name = "label6";
            label6.Size = new Size(149, 28);
            label6.TabIndex = 24;
            label6.Text = "Buscar usuario:";
            // 
            // txtBuscarPorNombre
            // 
            txtBuscarPorNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscarPorNombre.Location = new Point(181, 49);
            txtBuscarPorNombre.Margin = new Padding(3, 4, 3, 4);
            txtBuscarPorNombre.Name = "txtBuscarPorNombre";
            txtBuscarPorNombre.Size = new Size(182, 30);
            txtBuscarPorNombre.TabIndex = 11;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.GridColor = SystemColors.InactiveCaption;
            dgvUsuarios.Location = new Point(27, 87);
            dgvUsuarios.Margin = new Padding(3, 4, 3, 4);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersWidth = 51;
            dgvUsuarios.Size = new Size(483, 286);
            dgvUsuarios.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbRol);
            groupBox1.Controls.Add(btnDarDeAlta);
            groupBox1.Controls.Add(txtContraseña2);
            groupBox1.Controls.Add(lblCumple);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtContraseña1);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtNombreUsuario);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 89);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(495, 462);
            groupBox1.TabIndex = 45;
            groupBox1.TabStop = false;
            groupBox1.Text = "Alta de usuario";
            // 
            // cmbRol
            // 
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.FormattingEnabled = true;
            cmbRol.ItemHeight = 23;
            cmbRol.Location = new Point(221, 258);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(251, 31);
            cmbRol.TabIndex = 147;
            // 
            // btnDarDeAlta
            // 
            btnDarDeAlta.BackColor = SystemColors.GradientInactiveCaption;
            btnDarDeAlta.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnDarDeAlta.Location = new Point(338, 390);
            btnDarDeAlta.Margin = new Padding(3, 4, 3, 4);
            btnDarDeAlta.Name = "btnDarDeAlta";
            btnDarDeAlta.Size = new Size(134, 42);
            btnDarDeAlta.TabIndex = 5;
            btnDarDeAlta.Text = "Dar de alta";
            btnDarDeAlta.UseVisualStyleBackColor = false;
            btnDarDeAlta.Click += btnDarDeAlta_Click;
            // 
            // txtContraseña2
            // 
            txtContraseña2.BackColor = SystemColors.GradientInactiveCaption;
            txtContraseña2.Location = new Point(221, 189);
            txtContraseña2.Margin = new Padding(3, 2, 3, 2);
            txtContraseña2.Name = "txtContraseña2";
            txtContraseña2.Size = new Size(251, 30);
            txtContraseña2.TabIndex = 3;
            txtContraseña2.UseSystemPasswordChar = true;
            // 
            // lblCumple
            // 
            lblCumple.AutoSize = true;
            lblCumple.Location = new Point(21, 539);
            lblCumple.Name = "lblCumple";
            lblCumple.Size = new Size(0, 23);
            lblCumple.TabIndex = 57;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 261);
            label1.Name = "label1";
            label1.Size = new Size(45, 28);
            label1.TabIndex = 56;
            label1.Text = "Rol:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(21, 61);
            label4.Name = "label4";
            label4.Size = new Size(194, 28);
            label4.TabIndex = 51;
            label4.Text = "Nombre de usuario:";
            // 
            // txtContraseña1
            // 
            txtContraseña1.BackColor = SystemColors.GradientInactiveCaption;
            txtContraseña1.Location = new Point(221, 124);
            txtContraseña1.Margin = new Padding(3, 2, 3, 2);
            txtContraseña1.MaxLength = 20;
            txtContraseña1.Name = "txtContraseña1";
            txtContraseña1.Size = new Size(251, 30);
            txtContraseña1.TabIndex = 2;
            txtContraseña1.UseSystemPasswordChar = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(21, 191);
            label5.Name = "label5";
            label5.Size = new Size(186, 28);
            label5.TabIndex = 49;
            label5.Text = "Repetir contraseña:";
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.BackColor = SystemColors.GradientInactiveCaption;
            txtNombreUsuario.Location = new Point(221, 63);
            txtNombreUsuario.Margin = new Padding(3, 2, 3, 2);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(251, 30);
            txtNombreUsuario.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 124);
            label2.Name = "label2";
            label2.Size = new Size(119, 28);
            label2.TabIndex = 47;
            label2.Text = "Contraseña:";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(1112, 609);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 12;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 9);
            label8.Name = "label8";
            label8.Size = new Size(1234, 54);
            label8.TabIndex = 49;
            label8.Text = "GESTIÓN DE USUARIOS";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmUsuarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(1258, 684);
            Controls.Add(label8);
            Controls.Add(gbCartera);
            Controls.Add(groupBox1);
            Controls.Add(btnVolver);
            Name = "FrmUsuarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmUsuarios";
            FormClosed += FrmUsuarios_FormClosed;
            Load += FrmUsuarios_Load;
            gbCartera.ResumeLayout(false);
            gbCartera.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbCartera;
        private Label label6;
        private TextBox txtBuscarPorNombre;
        private DataGridView dgvUsuarios;
        private GroupBox groupBox1;
        private Button btnDarDeAlta;
        private TextBox txtContraseña2;
        private Label lblCumple;
        private Label label1;
        private Label label4;
        private TextBox txtContraseña1;
        private Label label5;
        private TextBox txtNombreUsuario;
        private Label label2;
        private Button btnVolver;
        private Button btnModif;
        private Button btnDesbloquear;
        private Button btnBloquear;
        private Button btnReactivar;
        private ComboBox cmbRol;
        private Button btnDarDeBaja;
        private Label label8;
    }
}