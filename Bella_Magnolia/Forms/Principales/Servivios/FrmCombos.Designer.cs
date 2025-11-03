namespace L1_GUI.Forms.Principales.Servivios
{
    partial class FrmCombos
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            servicioBEBindingSource = new BindingSource(components);
            servicioBEBindingSource1 = new BindingSource(components);
            btnVolver = new Button();
            groupBox3 = new GroupBox();
            label5 = new Label();
            label3 = new Label();
            lbServiciosCombo = new ListBox();
            btnModificar = new Button();
            btnEliminar = new Button();
            dgvCombos = new DataGridView();
            groupBox2 = new GroupBox();
            txtNombre = new TextBox();
            label2 = new Label();
            btnAlta = new Button();
            label8 = new Label();
            dgvServicios = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)servicioBEBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)servicioBEBindingSource1).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCombos).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(990, 53);
            label1.TabIndex = 43;
            label1.Text = "GESTIÓN DE COMBOS";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // servicioBEBindingSource
            // 
            servicioBEBindingSource.DataSource = typeof(L2_BE.ServicioBE);
            // 
            // servicioBEBindingSource1
            // 
            servicioBEBindingSource1.DataSource = typeof(L2_BE.ServicioBE);
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(868, 647);
            btnVolver.Margin = new Padding(3, 2, 3, 2);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(116, 42);
            btnVolver.TabIndex = 7;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(lbServiciosCombo);
            groupBox3.Controls.Add(btnModificar);
            groupBox3.Controls.Add(btnEliminar);
            groupBox3.Controls.Add(dgvCombos);
            groupBox3.Location = new Point(503, 84);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(499, 511);
            groupBox3.TabIndex = 51;
            groupBox3.TabStop = false;
            groupBox3.Text = "Combos activos";
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI Light", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(44, 24);
            label5.Name = "label5";
            label5.Size = new Size(284, 28);
            label5.TabIndex = 59;
            label5.Text = "Combos";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI Light", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(44, 296);
            label3.Name = "label3";
            label3.Size = new Size(284, 28);
            label3.TabIndex = 58;
            label3.Text = "Servicios del combo";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbServiciosCombo
            // 
            lbServiciosCombo.BackColor = SystemColors.GradientInactiveCaption;
            lbServiciosCombo.FormattingEnabled = true;
            lbServiciosCombo.Location = new Point(44, 327);
            lbServiciosCombo.Name = "lbServiciosCombo";
            lbServiciosCombo.Size = new Size(284, 124);
            lbServiciosCombo.TabIndex = 57;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = SystemColors.GradientInactiveCaption;
            btnModificar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnModificar.Location = new Point(365, 196);
            btnModificar.Margin = new Padding(3, 2, 3, 2);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(116, 42);
            btnModificar.TabIndex = 54;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = SystemColors.GradientInactiveCaption;
            btnEliminar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnEliminar.Location = new Point(365, 78);
            btnEliminar.Margin = new Padding(3, 2, 3, 2);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(116, 42);
            btnEliminar.TabIndex = 55;
            btnEliminar.Text = "Dar de baja";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click_1;
            // 
            // dgvCombos
            // 
            dgvCombos.AllowUserToAddRows = false;
            dgvCombos.AllowUserToDeleteRows = false;
            dgvCombos.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvCombos.ColumnHeadersHeight = 29;
            dgvCombos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCombos.GridColor = SystemColors.InactiveCaption;
            dgvCombos.Location = new Point(44, 55);
            dgvCombos.Margin = new Padding(3, 2, 3, 2);
            dgvCombos.Name = "dgvCombos";
            dgvCombos.ReadOnly = true;
            dgvCombos.RowHeadersWidth = 51;
            dgvCombos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCombos.Size = new Size(284, 224);
            dgvCombos.TabIndex = 56;
            dgvCombos.CellClick += dgvCombos_CellClick;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtNombre);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(btnAlta);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(dgvServicios);
            groupBox2.Location = new Point(12, 84);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(452, 511);
            groupBox2.TabIndex = 52;
            groupBox2.TabStop = false;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtNombre.Location = new Point(108, 53);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(255, 27);
            txtNombre.TabIndex = 69;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(10, 49);
            label2.Name = "label2";
            label2.Size = new Size(92, 28);
            label2.TabIndex = 70;
            label2.Text = "Nombre:";
            // 
            // btnAlta
            // 
            btnAlta.BackColor = SystemColors.GradientInactiveCaption;
            btnAlta.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnAlta.Location = new Point(279, 401);
            btnAlta.Margin = new Padding(3, 2, 3, 2);
            btnAlta.Name = "btnAlta";
            btnAlta.Size = new Size(136, 50);
            btnAlta.TabIndex = 53;
            btnAlta.Text = "Alta de combo";
            btnAlta.UseVisualStyleBackColor = false;
            btnAlta.Click += btnAlta_Click_1;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI Light", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(62, 135);
            label8.Name = "label8";
            label8.Size = new Size(353, 28);
            label8.TabIndex = 68;
            label8.Text = "Servicios disponibles";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvServicios
            // 
            dgvServicios.AllowUserToAddRows = false;
            dgvServicios.AllowUserToDeleteRows = false;
            dgvServicios.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvServicios.ColumnHeadersHeight = 29;
            dgvServicios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvServicios.GridColor = SystemColors.InactiveCaption;
            dgvServicios.Location = new Point(62, 165);
            dgvServicios.Margin = new Padding(3, 2, 3, 2);
            dgvServicios.Name = "dgvServicios";
            dgvServicios.ReadOnly = true;
            dgvServicios.RowHeadersWidth = 51;
            dgvServicios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServicios.Size = new Size(353, 193);
            dgvServicios.TabIndex = 5;
            // 
            // FrmCombos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(1014, 700);
            Controls.Add(groupBox2);
            Controls.Add(label1);
            Controls.Add(btnVolver);
            Controls.Add(groupBox3);
            Name = "FrmCombos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Combos";
            FormClosed += FrmCombos_FormClosed;
            Load += FrmCombos_Load;
            ((System.ComponentModel.ISupportInitialize)servicioBEBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)servicioBEBindingSource1).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCombos).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button btnVolver;
        private GroupBox groupBox3;
        private Label label5;
        private Label label3;
        private ListBox lbServiciosCombo;
        private Button btnModificar;
        private Button btnEliminar;
        private DataGridView dgvCombos;
        private BindingSource servicioBEBindingSource;
        private BindingSource servicioBEBindingSource1;
        private GroupBox groupBox2;
        private TextBox txtNombre;
        private Label label2;
        private Button btnAlta;
        private Label label8;
        private DataGridView dgvServicios;
    }
}