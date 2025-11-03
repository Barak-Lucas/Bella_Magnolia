namespace L1_GUI.Forms.Principales
{
    partial class FrmStock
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
            gbCartera = new GroupBox();
            btnMenos = new Button();
            btnMas = new Button();
            btnModificar = new Button();
            btnBaja = new Button();
            groupBox4 = new GroupBox();
            txtBuscar = new TextBox();
            groupBox3 = new GroupBox();
            rbExistDES = new RadioButton();
            rbPrecio = new RadioButton();
            rbExistencias = new RadioButton();
            rbCategoria = new RadioButton();
            dgvProductos = new DataGridView();
            groupBox1 = new GroupBox();
            btnNuevaCategoria = new Button();
            label3 = new Label();
            txtPrecio = new TextBox();
            cmbCategoria = new ComboBox();
            label1 = new Label();
            label4 = new Label();
            btnDarDeAlta = new Button();
            txtDesc = new TextBox();
            lblCumple = new Label();
            txtNombre = new TextBox();
            label5 = new Label();
            txtCodigo = new TextBox();
            label2 = new Label();
            btnVolver = new Button();
            gbCartera.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 9);
            label8.Name = "label8";
            label8.Size = new Size(1358, 54);
            label8.TabIndex = 53;
            label8.Text = "GESTIÓN DE STOCK";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbCartera
            // 
            gbCartera.Controls.Add(btnNuevaCategoria);
            gbCartera.Controls.Add(btnMenos);
            gbCartera.Controls.Add(btnMas);
            gbCartera.Controls.Add(btnModificar);
            gbCartera.Controls.Add(btnBaja);
            gbCartera.Controls.Add(groupBox4);
            gbCartera.Controls.Add(groupBox3);
            gbCartera.Controls.Add(dgvProductos);
            gbCartera.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbCartera.Location = new Point(540, 89);
            gbCartera.Margin = new Padding(3, 4, 3, 4);
            gbCartera.Name = "gbCartera";
            gbCartera.Padding = new Padding(3, 4, 3, 4);
            gbCartera.Size = new Size(830, 522);
            gbCartera.TabIndex = 52;
            gbCartera.TabStop = false;
            gbCartera.Text = "Inventario";
            // 
            // btnMenos
            // 
            btnMenos.BackColor = SystemColors.GradientInactiveCaption;
            btnMenos.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnMenos.Location = new Point(675, 353);
            btnMenos.Margin = new Padding(3, 4, 3, 4);
            btnMenos.Name = "btnMenos";
            btnMenos.Size = new Size(134, 42);
            btnMenos.TabIndex = 15;
            btnMenos.Text = "Existencias -";
            btnMenos.UseVisualStyleBackColor = false;
            btnMenos.Click += btnMenos_Click;
            // 
            // btnMas
            // 
            btnMas.BackColor = SystemColors.GradientInactiveCaption;
            btnMas.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnMas.Location = new Point(673, 276);
            btnMas.Margin = new Padding(3, 4, 3, 4);
            btnMas.Name = "btnMas";
            btnMas.Size = new Size(134, 42);
            btnMas.TabIndex = 14;
            btnMas.Text = "Existencias +";
            btnMas.UseVisualStyleBackColor = false;
            btnMas.Click += btnMas_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = SystemColors.GradientInactiveCaption;
            btnModificar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnModificar.Location = new Point(673, 196);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(134, 42);
            btnModificar.TabIndex = 12;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnBaja
            // 
            btnBaja.BackColor = SystemColors.GradientInactiveCaption;
            btnBaja.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnBaja.Location = new Point(673, 121);
            btnBaja.Margin = new Padding(3, 4, 3, 4);
            btnBaja.Name = "btnBaja";
            btnBaja.Size = new Size(134, 42);
            btnBaja.TabIndex = 11;
            btnBaja.Text = "Dar de baja";
            btnBaja.UseVisualStyleBackColor = false;
            btnBaja.Click += btnBaja_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtBuscar);
            groupBox4.Font = new Font("Segoe UI Semilight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(39, 30);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(317, 82);
            groupBox4.TabIndex = 49;
            groupBox4.TabStop = false;
            groupBox4.Text = "Buscar";
            // 
            // txtBuscar
            // 
            txtBuscar.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscar.Location = new Point(19, 35);
            txtBuscar.Margin = new Padding(3, 2, 3, 2);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(279, 30);
            txtBuscar.TabIndex = 7;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(rbExistDES);
            groupBox3.Controls.Add(rbPrecio);
            groupBox3.Controls.Add(rbExistencias);
            groupBox3.Controls.Add(rbCategoria);
            groupBox3.Font = new Font("Segoe UI Semilight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(39, 404);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(599, 84);
            groupBox3.TabIndex = 48;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ordenar por";
            // 
            // rbExistDES
            // 
            rbExistDES.AutoSize = true;
            rbExistDES.Location = new Point(440, 35);
            rbExistDES.Margin = new Padding(3, 4, 3, 4);
            rbExistDES.Name = "rbExistDES";
            rbExistDES.Size = new Size(144, 27);
            rbExistDES.TabIndex = 11;
            rbExistDES.TabStop = true;
            rbExistDES.Text = "Existencias DES";
            rbExistDES.UseVisualStyleBackColor = true;
            rbExistDES.CheckedChanged += rbExistDES_CheckedChanged;
            // 
            // rbPrecio
            // 
            rbPrecio.AutoSize = true;
            rbPrecio.Location = new Point(161, 35);
            rbPrecio.Margin = new Padding(3, 4, 3, 4);
            rbPrecio.Name = "rbPrecio";
            rbPrecio.Size = new Size(77, 27);
            rbPrecio.TabIndex = 10;
            rbPrecio.TabStop = true;
            rbPrecio.Text = "Precio";
            rbPrecio.UseVisualStyleBackColor = true;
            rbPrecio.CheckedChanged += rbPrecio_CheckedChanged;
            // 
            // rbExistencias
            // 
            rbExistencias.AutoSize = true;
            rbExistencias.Location = new Point(271, 35);
            rbExistencias.Margin = new Padding(3, 4, 3, 4);
            rbExistencias.Name = "rbExistencias";
            rbExistencias.Size = new Size(145, 27);
            rbExistencias.TabIndex = 9;
            rbExistencias.TabStop = true;
            rbExistencias.Text = "Existencias ASC";
            rbExistencias.UseVisualStyleBackColor = true;
            rbExistencias.CheckedChanged += rbExistencias_CheckedChanged;
            // 
            // rbCategoria
            // 
            rbCategoria.AutoSize = true;
            rbCategoria.Location = new Point(19, 35);
            rbCategoria.Margin = new Padding(3, 4, 3, 4);
            rbCategoria.Name = "rbCategoria";
            rbCategoria.Size = new Size(104, 27);
            rbCategoria.TabIndex = 8;
            rbCategoria.TabStop = true;
            rbCategoria.Text = "Categoría";
            rbCategoria.UseVisualStyleBackColor = true;
            rbCategoria.CheckedChanged += rbCategoria_CheckedChanged;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.GridColor = SystemColors.InactiveCaption;
            dgvProductos.Location = new Point(39, 121);
            dgvProductos.Margin = new Padding(3, 4, 3, 4);
            dgvProductos.MultiSelect = false;
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(599, 274);
            dgvProductos.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtPrecio);
            groupBox1.Controls.Add(cmbCategoria);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnDarDeAlta);
            groupBox1.Controls.Add(txtDesc);
            groupBox1.Controls.Add(lblCumple);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtCodigo);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 89);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(496, 522);
            groupBox1.TabIndex = 51;
            groupBox1.TabStop = false;
            groupBox1.Text = "Alta de producto";
            // 
            // btnNuevaCategoria
            // 
            btnNuevaCategoria.BackColor = SystemColors.GradientInactiveCaption;
            btnNuevaCategoria.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnNuevaCategoria.Location = new Point(675, 431);
            btnNuevaCategoria.Margin = new Padding(3, 4, 3, 4);
            btnNuevaCategoria.Name = "btnNuevaCategoria";
            btnNuevaCategoria.Size = new Size(132, 42);
            btnNuevaCategoria.TabIndex = 54;
            btnNuevaCategoria.Text = "Categorías";
            btnNuevaCategoria.UseVisualStyleBackColor = false;
            btnNuevaCategoria.Click += btnNuevaCategoria_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(24, 55);
            label3.Name = "label3";
            label3.Size = new Size(73, 28);
            label3.TabIndex = 156;
            label3.Text = "Precio:";
            // 
            // txtPrecio
            // 
            txtPrecio.BackColor = SystemColors.GradientInactiveCaption;
            txtPrecio.Font = new Font("Segoe UI", 10.2F);
            txtPrecio.Location = new Point(165, 57);
            txtPrecio.Margin = new Padding(3, 2, 3, 2);
            txtPrecio.MaxLength = 20;
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(301, 30);
            txtPrecio.TabIndex = 1;
            txtPrecio.KeyPress += txtPrecio_KeyPress;
            txtPrecio.Leave += txtPrecio_Leave;
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.ItemHeight = 23;
            cmbCategoria.Location = new Point(165, 247);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(301, 31);
            cmbCategoria.TabIndex = 152;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(24, 249);
            label1.Name = "label1";
            label1.Size = new Size(103, 28);
            label1.TabIndex = 151;
            label1.Text = "Categoría:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(24, 184);
            label4.Name = "label4";
            label4.Size = new Size(92, 28);
            label4.TabIndex = 148;
            label4.Text = "Nombre:";
            // 
            // btnDarDeAlta
            // 
            btnDarDeAlta.BackColor = SystemColors.GradientInactiveCaption;
            btnDarDeAlta.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnDarDeAlta.Location = new Point(334, 455);
            btnDarDeAlta.Margin = new Padding(3, 4, 3, 4);
            btnDarDeAlta.Name = "btnDarDeAlta";
            btnDarDeAlta.Size = new Size(132, 42);
            btnDarDeAlta.TabIndex = 6;
            btnDarDeAlta.Text = "Dar de alta";
            btnDarDeAlta.UseVisualStyleBackColor = false;
            btnDarDeAlta.Click += btnDarDeAlta_Click;
            // 
            // txtDesc
            // 
            txtDesc.BackColor = SystemColors.GradientInactiveCaption;
            txtDesc.Font = new Font("Segoe UI", 10.2F);
            txtDesc.Location = new Point(165, 322);
            txtDesc.Margin = new Padding(3, 2, 3, 2);
            txtDesc.Multiline = true;
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(301, 91);
            txtDesc.TabIndex = 5;
            txtDesc.UseSystemPasswordChar = true;
            // 
            // lblCumple
            // 
            lblCumple.AutoSize = true;
            lblCumple.Location = new Point(21, 538);
            lblCumple.Name = "lblCumple";
            lblCumple.Size = new Size(0, 23);
            lblCumple.TabIndex = 57;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtNombre.Font = new Font("Segoe UI", 10.2F);
            txtNombre.Location = new Point(165, 186);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.MaxLength = 20;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(301, 30);
            txtNombre.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(24, 119);
            label5.Name = "label5";
            label5.Size = new Size(82, 28);
            label5.TabIndex = 49;
            label5.Text = "Código:";
            // 
            // txtCodigo
            // 
            txtCodigo.BackColor = SystemColors.GradientInactiveCaption;
            txtCodigo.Font = new Font("Segoe UI", 10.2F);
            txtCodigo.Location = new Point(165, 121);
            txtCodigo.Margin = new Padding(3, 2, 3, 2);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(301, 30);
            txtCodigo.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(24, 320);
            label2.Name = "label2";
            label2.Size = new Size(122, 28);
            label2.TabIndex = 47;
            label2.Text = "Descripción:";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(1213, 637);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 13;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // FrmStock
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(1382, 714);
            Controls.Add(label8);
            Controls.Add(gbCartera);
            Controls.Add(groupBox1);
            Controls.Add(btnVolver);
            Name = "FrmStock";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stock";
            FormClosed += FrmStock_FormClosed;
            Load += FrmStock_Load;
            gbCartera.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label8;
        private GroupBox gbCartera;
        private DataGridView dgvProductos;
        private GroupBox groupBox1;
        private Button btnDarDeAlta;
        private TextBox txtDesc;
        private Label lblCumple;
        private TextBox txtNombre;
        private Label label5;
        private TextBox txtCodigo;
        private Label label2;
        private Button btnVolver;
        private Label label4;
        private GroupBox groupBox4;
        private TextBox txtBuscar;
        private GroupBox groupBox3;
        private RadioButton rbExistencias;
        private RadioButton rbCategoria;
        private Button btnModificar;
        private Button btnBaja;
        private Label label3;
        private TextBox txtPrecio;
        private ComboBox cmbCategoria;
        private Label label1;
        private Button btnMenos;
        private Button btnMas;
        private RadioButton rbPrecio;
        private RadioButton rbExistDES;
        private Button btnNuevaCategoria;
    }
}