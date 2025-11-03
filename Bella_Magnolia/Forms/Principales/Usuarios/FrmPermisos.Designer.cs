namespace L1_GUI.Forms.Principales.Usuarios
{
    partial class FrmPermisos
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
            tvUsuario = new TreeView();
            tvRolesYPermisosUsuario = new TreeView();
            tvPermisosPorRol = new TreeView();
            tvRoles = new TreeView();
            tvPermisos = new TreeView();
            label9 = new Label();
            txtIdPermiso = new TextBox();
            label8 = new Label();
            label11 = new Label();
            txtNombrePermiso = new TextBox();
            txtIdRol = new TextBox();
            label6 = new Label();
            label25 = new Label();
            label24 = new Label();
            label23 = new Label();
            label22 = new Label();
            btnDesasociarPermisoUsuario = new Button();
            btnAsociarPermisoUsuario = new Button();
            AsociarRolUsuario = new Button();
            btnDesasiociarRolUsuario = new Button();
            label10 = new Label();
            btnEliminarRol = new Button();
            btnModifRol = new Button();
            label7 = new Label();
            txtNombreRolAlta = new TextBox();
            cbActivo = new CheckBox();
            cbBloqueado = new CheckBox();
            txtNombreUsuario = new TextBox();
            label1 = new Label();
            btnAltaRol = new Button();
            txtIdUsuario = new TextBox();
            label3 = new Label();
            cmbListaRoles = new ComboBox();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            btnAsociarPermisoArol = new Button();
            btnDesasociarPermisoArol = new Button();
            groupBox1.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // tvUsuario
            // 
            tvUsuario.BackColor = SystemColors.GradientInactiveCaption;
            tvUsuario.Location = new Point(16, 375);
            tvUsuario.Name = "tvUsuario";
            tvUsuario.Size = new Size(247, 286);
            tvUsuario.TabIndex = 168;
            tvUsuario.AfterSelect += tvUsuario_AfterSelect;
            // 
            // tvRolesYPermisosUsuario
            // 
            tvRolesYPermisosUsuario.BackColor = SystemColors.GradientInactiveCaption;
            tvRolesYPermisosUsuario.Location = new Point(1110, 375);
            tvRolesYPermisosUsuario.Name = "tvRolesYPermisosUsuario";
            tvRolesYPermisosUsuario.Size = new Size(247, 286);
            tvRolesYPermisosUsuario.TabIndex = 167;
            // 
            // tvPermisosPorRol
            // 
            tvPermisosPorRol.BackColor = SystemColors.GradientInactiveCaption;
            tvPermisosPorRol.Location = new Point(834, 375);
            tvPermisosPorRol.Name = "tvPermisosPorRol";
            tvPermisosPorRol.Size = new Size(247, 286);
            tvPermisosPorRol.TabIndex = 166;
            tvPermisosPorRol.AfterSelect += tvPermisosPorRol_AfterSelect;
            // 
            // tvRoles
            // 
            tvRoles.BackColor = SystemColors.GradientInactiveCaption;
            tvRoles.Location = new Point(561, 375);
            tvRoles.Name = "tvRoles";
            tvRoles.Size = new Size(247, 286);
            tvRoles.TabIndex = 165;
            tvRoles.AfterSelect += tvRoles_AfterSelect;
            // 
            // tvPermisos
            // 
            tvPermisos.BackColor = SystemColors.GradientInactiveCaption;
            tvPermisos.Location = new Point(289, 375);
            tvPermisos.Name = "tvPermisos";
            tvPermisos.Size = new Size(247, 286);
            tvPermisos.TabIndex = 164;
            tvPermisos.AfterSelect += tvPermisos_AfterSelect;
            // 
            // label9
            // 
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(14, 349);
            label9.Name = "label9";
            label9.Size = new Size(249, 23);
            label9.TabIndex = 163;
            label9.Text = "Usuarios";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtIdPermiso
            // 
            txtIdPermiso.BackColor = SystemColors.GradientInactiveCaption;
            txtIdPermiso.Enabled = false;
            txtIdPermiso.Location = new Point(92, 56);
            txtIdPermiso.Multiline = true;
            txtIdPermiso.Name = "txtIdPermiso";
            txtIdPermiso.Size = new Size(68, 24);
            txtIdPermiso.TabIndex = 161;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(9, 56);
            label8.Name = "label8";
            label8.Size = new Size(31, 23);
            label8.TabIndex = 162;
            label8.Text = "ID:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(9, 115);
            label11.Name = "label11";
            label11.Size = new Size(77, 23);
            label11.TabIndex = 160;
            label11.Text = "Nombre:";
            // 
            // txtNombrePermiso
            // 
            txtNombrePermiso.BackColor = SystemColors.GradientInactiveCaption;
            txtNombrePermiso.Enabled = false;
            txtNombrePermiso.Location = new Point(92, 114);
            txtNombrePermiso.Name = "txtNombrePermiso";
            txtNombrePermiso.Size = new Size(206, 27);
            txtNombrePermiso.TabIndex = 159;
            // 
            // txtIdRol
            // 
            txtIdRol.BackColor = SystemColors.GradientInactiveCaption;
            txtIdRol.Enabled = false;
            txtIdRol.Location = new Point(572, 55);
            txtIdRol.Multiline = true;
            txtIdRol.Name = "txtIdRol";
            txtIdRol.Size = new Size(68, 24);
            txtIdRol.TabIndex = 157;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(537, 55);
            label6.Name = "label6";
            label6.Size = new Size(31, 23);
            label6.TabIndex = 158;
            label6.Text = "ID:";
            // 
            // label25
            // 
            label25.BackColor = Color.Transparent;
            label25.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label25.Location = new Point(1110, 349);
            label25.Name = "label25";
            label25.Size = new Size(242, 23);
            label25.TabIndex = 156;
            label25.Text = "Roles y permisos del usuario";
            label25.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label24
            // 
            label24.BackColor = Color.Transparent;
            label24.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label24.Location = new Point(839, 349);
            label24.Name = "label24";
            label24.Size = new Size(242, 23);
            label24.TabIndex = 155;
            label24.Text = "Permisos por rol";
            label24.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label23
            // 
            label23.BackColor = Color.Transparent;
            label23.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label23.Location = new Point(289, 349);
            label23.Name = "label23";
            label23.Size = new Size(247, 23);
            label23.TabIndex = 154;
            label23.Text = "Permisos";
            label23.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label22
            // 
            label22.BackColor = Color.Transparent;
            label22.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label22.Location = new Point(561, 349);
            label22.Name = "label22";
            label22.Size = new Size(242, 23);
            label22.TabIndex = 153;
            label22.Text = "Roles";
            label22.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDesasociarPermisoUsuario
            // 
            btnDesasociarPermisoUsuario.BackColor = SystemColors.GradientInactiveCaption;
            btnDesasociarPermisoUsuario.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDesasociarPermisoUsuario.ForeColor = SystemColors.ActiveCaptionText;
            btnDesasociarPermisoUsuario.Location = new Point(361, 254);
            btnDesasociarPermisoUsuario.Name = "btnDesasociarPermisoUsuario";
            btnDesasociarPermisoUsuario.Size = new Size(142, 54);
            btnDesasociarPermisoUsuario.TabIndex = 128;
            btnDesasociarPermisoUsuario.Text = "Desasociar permiso a usuario";
            btnDesasociarPermisoUsuario.UseVisualStyleBackColor = false;
            btnDesasociarPermisoUsuario.Click += btnDesasociarPermisoUsuario_Click;
            // 
            // btnAsociarPermisoUsuario
            // 
            btnAsociarPermisoUsuario.BackColor = SystemColors.GradientInactiveCaption;
            btnAsociarPermisoUsuario.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnAsociarPermisoUsuario.ForeColor = SystemColors.ActiveCaptionText;
            btnAsociarPermisoUsuario.Location = new Point(29, 254);
            btnAsociarPermisoUsuario.Name = "btnAsociarPermisoUsuario";
            btnAsociarPermisoUsuario.Size = new Size(142, 54);
            btnAsociarPermisoUsuario.TabIndex = 127;
            btnAsociarPermisoUsuario.Text = "Asociar permiso a usuario";
            btnAsociarPermisoUsuario.UseVisualStyleBackColor = false;
            btnAsociarPermisoUsuario.Click += btnAsociarPermisoUsuario_Click;
            // 
            // AsociarRolUsuario
            // 
            AsociarRolUsuario.BackColor = SystemColors.GradientInactiveCaption;
            AsociarRolUsuario.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            AsociarRolUsuario.ForeColor = SystemColors.ActiveCaptionText;
            AsociarRolUsuario.Location = new Point(549, 254);
            AsociarRolUsuario.Name = "AsociarRolUsuario";
            AsociarRolUsuario.Size = new Size(142, 54);
            AsociarRolUsuario.TabIndex = 144;
            AsociarRolUsuario.Text = "Asociar rol a usuario";
            AsociarRolUsuario.UseVisualStyleBackColor = false;
            AsociarRolUsuario.Click += AsociarRolUsuario_Click;
            // 
            // btnDesasiociarRolUsuario
            // 
            btnDesasiociarRolUsuario.BackColor = SystemColors.GradientInactiveCaption;
            btnDesasiociarRolUsuario.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDesasiociarRolUsuario.ForeColor = SystemColors.ActiveCaptionText;
            btnDesasiociarRolUsuario.Location = new Point(736, 254);
            btnDesasiociarRolUsuario.Name = "btnDesasiociarRolUsuario";
            btnDesasiociarRolUsuario.Size = new Size(142, 54);
            btnDesasiociarRolUsuario.TabIndex = 145;
            btnDesasiociarRolUsuario.Text = "Desasociar rol a usuario";
            btnDesasiociarRolUsuario.UseVisualStyleBackColor = false;
            btnDesasiociarRolUsuario.Click += btnDesasiociarRolUsuario_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(549, 186);
            label10.Name = "label10";
            label10.Size = new Size(113, 23);
            label10.TabIndex = 146;
            label10.Text = "Lista de roles:";
            // 
            // btnEliminarRol
            // 
            btnEliminarRol.BackColor = Color.IndianRed;
            btnEliminarRol.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnEliminarRol.ForeColor = SystemColors.ButtonHighlight;
            btnEliminarRol.Location = new Point(779, 117);
            btnEliminarRol.Name = "btnEliminarRol";
            btnEliminarRol.Size = new Size(99, 33);
            btnEliminarRol.TabIndex = 142;
            btnEliminarRol.Text = "Eliminar";
            btnEliminarRol.UseVisualStyleBackColor = false;
            btnEliminarRol.Click += btnEliminarRol_Click;
            // 
            // btnModifRol
            // 
            btnModifRol.BackColor = SystemColors.GradientInactiveCaption;
            btnModifRol.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnModifRol.ForeColor = SystemColors.ActiveCaptionText;
            btnModifRol.Location = new Point(668, 117);
            btnModifRol.Name = "btnModifRol";
            btnModifRol.Size = new Size(99, 33);
            btnModifRol.TabIndex = 141;
            btnModifRol.Text = "Modificar";
            btnModifRol.UseVisualStyleBackColor = false;
            btnModifRol.Click += btnModifRol_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(646, 56);
            label7.Name = "label7";
            label7.Size = new Size(77, 23);
            label7.TabIndex = 139;
            label7.Text = "Nombre:";
            // 
            // txtNombreRolAlta
            // 
            txtNombreRolAlta.BackColor = SystemColors.GradientInactiveCaption;
            txtNombreRolAlta.Location = new Point(729, 55);
            txtNombreRolAlta.Name = "txtNombreRolAlta";
            txtNombreRolAlta.Size = new Size(149, 27);
            txtNombreRolAlta.TabIndex = 138;
            // 
            // cbActivo
            // 
            cbActivo.AutoSize = true;
            cbActivo.Enabled = false;
            cbActivo.Location = new Point(320, 117);
            cbActivo.Name = "cbActivo";
            cbActivo.Size = new Size(73, 24);
            cbActivo.TabIndex = 136;
            cbActivo.Text = "Activo";
            cbActivo.UseVisualStyleBackColor = true;
            // 
            // cbBloqueado
            // 
            cbBloqueado.AutoSize = true;
            cbBloqueado.Enabled = false;
            cbBloqueado.Location = new Point(320, 54);
            cbBloqueado.Name = "cbBloqueado";
            cbBloqueado.Size = new Size(104, 24);
            cbBloqueado.TabIndex = 135;
            cbBloqueado.Text = "Bloqueado";
            cbBloqueado.UseVisualStyleBackColor = true;
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.BackColor = SystemColors.GradientInactiveCaption;
            txtNombreUsuario.Enabled = false;
            txtNombreUsuario.Location = new Point(123, 117);
            txtNombreUsuario.Multiline = true;
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(179, 24);
            txtNombreUsuario.TabIndex = 133;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 118);
            label1.Name = "label1";
            label1.Size = new Size(77, 23);
            label1.TabIndex = 131;
            label1.Text = "Nombre:";
            // 
            // btnAltaRol
            // 
            btnAltaRol.BackColor = SystemColors.GradientInactiveCaption;
            btnAltaRol.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnAltaRol.ForeColor = SystemColors.ActiveCaptionText;
            btnAltaRol.Location = new Point(549, 117);
            btnAltaRol.Name = "btnAltaRol";
            btnAltaRol.Size = new Size(99, 33);
            btnAltaRol.TabIndex = 140;
            btnAltaRol.Text = "Alta";
            btnAltaRol.UseVisualStyleBackColor = false;
            btnAltaRol.Click += btnAltaRol_Click;
            // 
            // txtIdUsuario
            // 
            txtIdUsuario.BackColor = SystemColors.GradientInactiveCaption;
            txtIdUsuario.Enabled = false;
            txtIdUsuario.Location = new Point(123, 55);
            txtIdUsuario.Multiline = true;
            txtIdUsuario.Name = "txtIdUsuario";
            txtIdUsuario.Size = new Size(68, 24);
            txtIdUsuario.TabIndex = 129;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(14, 55);
            label3.Name = "label3";
            label3.Size = new Size(31, 23);
            label3.TabIndex = 130;
            label3.Text = "ID:";
            // 
            // cmbListaRoles
            // 
            cmbListaRoles.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbListaRoles.FormattingEnabled = true;
            cmbListaRoles.Location = new Point(668, 185);
            cmbListaRoles.Name = "cmbListaRoles";
            cmbListaRoles.Size = new Size(210, 28);
            cmbListaRoles.TabIndex = 143;
            cmbListaRoles.SelectedIndexChanged += cmbListaRoles_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtNombreUsuario);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cbActivo);
            groupBox1.Controls.Add(txtIdUsuario);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cbBloqueado);
            groupBox1.Location = new Point(15, 19);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(506, 165);
            groupBox1.TabIndex = 171;
            groupBox1.TabStop = false;
            groupBox1.Text = "Usuario";
            // 
            // groupBox2
            // 
            groupBox2.Location = new Point(15, 190);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(506, 129);
            groupBox2.TabIndex = 172;
            groupBox2.TabStop = false;
            // 
            // groupBox3
            // 
            groupBox3.Location = new Point(527, 19);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(381, 300);
            groupBox3.TabIndex = 173;
            groupBox3.TabStop = false;
            groupBox3.Text = "Roles";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnAsociarPermisoArol);
            groupBox4.Controls.Add(btnDesasociarPermisoArol);
            groupBox4.Controls.Add(txtNombrePermiso);
            groupBox4.Controls.Add(label11);
            groupBox4.Controls.Add(label8);
            groupBox4.Controls.Add(txtIdPermiso);
            groupBox4.Location = new Point(914, 19);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(453, 300);
            groupBox4.TabIndex = 174;
            groupBox4.TabStop = false;
            groupBox4.Text = "Permisos";
            // 
            // btnAsociarPermisoArol
            // 
            btnAsociarPermisoArol.BackColor = SystemColors.GradientInactiveCaption;
            btnAsociarPermisoArol.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnAsociarPermisoArol.ForeColor = SystemColors.ActiveCaptionText;
            btnAsociarPermisoArol.Location = new Point(38, 235);
            btnAsociarPermisoArol.Name = "btnAsociarPermisoArol";
            btnAsociarPermisoArol.Size = new Size(129, 54);
            btnAsociarPermisoArol.TabIndex = 72;
            btnAsociarPermisoArol.Text = "Asociar permiso a rol";
            btnAsociarPermisoArol.UseVisualStyleBackColor = false;
            btnAsociarPermisoArol.Click += btnAsociarPermisoArol_Click;
            // 
            // btnDesasociarPermisoArol
            // 
            btnDesasociarPermisoArol.BackColor = SystemColors.GradientInactiveCaption;
            btnDesasociarPermisoArol.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDesasociarPermisoArol.ForeColor = SystemColors.ActiveCaptionText;
            btnDesasociarPermisoArol.Location = new Point(299, 235);
            btnDesasociarPermisoArol.Name = "btnDesasociarPermisoArol";
            btnDesasociarPermisoArol.Size = new Size(129, 54);
            btnDesasociarPermisoArol.TabIndex = 73;
            btnDesasociarPermisoArol.Text = "Desasociar permiso a rol";
            btnDesasociarPermisoArol.UseVisualStyleBackColor = false;
            btnDesasociarPermisoArol.Click += btnDesasociarPermisoArol_Click;
            // 
            // FrmPermisos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(1382, 673);
            Controls.Add(tvUsuario);
            Controls.Add(tvRolesYPermisosUsuario);
            Controls.Add(tvPermisosPorRol);
            Controls.Add(tvRoles);
            Controls.Add(tvPermisos);
            Controls.Add(label9);
            Controls.Add(txtIdRol);
            Controls.Add(label6);
            Controls.Add(label25);
            Controls.Add(label24);
            Controls.Add(label23);
            Controls.Add(label22);
            Controls.Add(btnDesasociarPermisoUsuario);
            Controls.Add(btnAsociarPermisoUsuario);
            Controls.Add(AsociarRolUsuario);
            Controls.Add(btnDesasiociarRolUsuario);
            Controls.Add(label10);
            Controls.Add(btnEliminarRol);
            Controls.Add(btnModifRol);
            Controls.Add(label7);
            Controls.Add(txtNombreRolAlta);
            Controls.Add(btnAltaRol);
            Controls.Add(cmbListaRoles);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox4);
            Name = "FrmPermisos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmAbmUsuarios";
            FormClosed += FrmPermisos_FormClosed;
            Load += FrmPermisos_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TreeView tvUsuario;
        private TreeView tvRolesYPermisosUsuario;
        private TreeView tvPermisosPorRol;
        private TreeView tvRoles;
        private TreeView tvPermisos;
        private Label label9;
        private TextBox txtIdPermiso;
        private Label label8;
        private Label label11;
        private TextBox txtNombrePermiso;
        private TextBox txtIdRol;
        private Label label6;
        private Label label25;
        private Label label24;
        private Label label23;
        private Label label22;
        private Button btnDesasociarPermisoUsuario;
        private Button btnAsociarPermisoUsuario;
        private Button AsociarRolUsuario;
        private Button btnDesasiociarRolUsuario;
        private Label label10;
        private Button btnEliminarRol;
        private Button btnModifRol;
        private Label label7;
        private TextBox txtNombreRolAlta;
        private CheckBox cbActivo;
        private CheckBox cbBloqueado;
        private TextBox txtNombreUsuario;
        private Label label1;
        private Button btnAltaRol;
        private TextBox txtIdUsuario;
        private Label label3;
        private ComboBox cmbListaRoles;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Button btnAsociarPermisoArol;
        private Button btnDesasociarPermisoArol;
    }
}