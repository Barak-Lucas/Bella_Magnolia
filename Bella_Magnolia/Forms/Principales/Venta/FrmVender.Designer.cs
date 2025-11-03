namespace L1_GUI.Forms.Principales.Venta
{
    partial class FrmVender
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
            btnAgregar = new Button();
            groupBox4 = new GroupBox();
            txtBuscarProducto = new TextBox();
            dgvProductos = new DataGridView();
            btnVolver = new Button();
            label8 = new Label();
            groupBox1 = new GroupBox();
            label2 = new Label();
            btnQuitar = new Button();
            dgvCarrito = new DataGridView();
            label1 = new Label();
            btnTotalizar = new Button();
            groupBox5 = new GroupBox();
            txtCliente = new TextBox();
            txtSub = new TextBox();
            btnCliente = new Button();
            label4 = new Label();
            label3 = new Label();
            gbCartera.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // gbCartera
            // 
            gbCartera.Controls.Add(btnAgregar);
            gbCartera.Controls.Add(groupBox4);
            gbCartera.Controls.Add(dgvProductos);
            gbCartera.Font = new Font("Segoe UI Semilight", 10.2F);
            gbCartera.Location = new Point(12, 83);
            gbCartera.Margin = new Padding(3, 4, 3, 4);
            gbCartera.Name = "gbCartera";
            gbCartera.Padding = new Padding(3, 4, 3, 4);
            gbCartera.Size = new Size(615, 484);
            gbCartera.TabIndex = 54;
            gbCartera.TabStop = false;
            gbCartera.Text = "Productos disponibles";
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = SystemColors.GradientInactiveCaption;
            btnAgregar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnAgregar.Location = new Point(418, 394);
            btnAgregar.Margin = new Padding(3, 4, 3, 4);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(164, 42);
            btnAgregar.TabIndex = 11;
            btnAgregar.Text = "Agregar al carrito";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtBuscarProducto);
            groupBox4.Font = new Font("Segoe UI Semilight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(39, 30);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(317, 82);
            groupBox4.TabIndex = 49;
            groupBox4.TabStop = false;
            groupBox4.Text = "Buscar";
            // 
            // txtBuscarProducto
            // 
            txtBuscarProducto.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscarProducto.Location = new Point(19, 35);
            txtBuscarProducto.Margin = new Padding(3, 2, 3, 2);
            txtBuscarProducto.Name = "txtBuscarProducto";
            txtBuscarProducto.Size = new Size(279, 30);
            txtBuscarProducto.TabIndex = 7;
            txtBuscarProducto.TextChanged += txtBuscarProducto_TextChanged;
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
            dgvProductos.Size = new Size(543, 265);
            dgvProductos.TabIndex = 0;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(1123, 668);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 53;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 9);
            label8.Name = "label8";
            label8.Size = new Size(1299, 54);
            label8.TabIndex = 55;
            label8.Text = "VENTA DE INSUMOS";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnQuitar);
            groupBox1.Controls.Add(dgvCarrito);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(684, 83);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(613, 484);
            groupBox1.TabIndex = 56;
            groupBox1.TabStop = false;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI Semilight", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlDarkDark;
            label2.Location = new Point(30, 47);
            label2.Name = "label2";
            label2.Size = new Size(543, 65);
            label2.TabIndex = 13;
            label2.Text = "Carrito";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnQuitar
            // 
            btnQuitar.BackColor = SystemColors.GradientInactiveCaption;
            btnQuitar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnQuitar.Location = new Point(409, 394);
            btnQuitar.Margin = new Padding(3, 4, 3, 4);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(164, 42);
            btnQuitar.TabIndex = 11;
            btnQuitar.Text = "Quitar del carrito";
            btnQuitar.UseVisualStyleBackColor = false;
            btnQuitar.Click += btnQuitar_Click;
            // 
            // dgvCarrito
            // 
            dgvCarrito.AllowUserToAddRows = false;
            dgvCarrito.AllowUserToDeleteRows = false;
            dgvCarrito.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvCarrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCarrito.GridColor = SystemColors.InactiveCaption;
            dgvCarrito.Location = new Point(30, 121);
            dgvCarrito.Margin = new Padding(3, 4, 3, 4);
            dgvCarrito.MultiSelect = false;
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.ReadOnly = true;
            dgvCarrito.RowHeadersWidth = 51;
            dgvCarrito.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCarrito.Size = new Size(543, 265);
            dgvCarrito.TabIndex = 0;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semilight", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(588, 589);
            label1.Name = "label1";
            label1.Size = new Size(144, 139);
            label1.TabIndex = 12;
            label1.Text = "\U0001f6d2";
            // 
            // btnTotalizar
            // 
            btnTotalizar.BackColor = SystemColors.GradientInactiveCaption;
            btnTotalizar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnTotalizar.Location = new Point(773, 668);
            btnTotalizar.Margin = new Padding(3, 4, 3, 4);
            btnTotalizar.Name = "btnTotalizar";
            btnTotalizar.Size = new Size(134, 42);
            btnTotalizar.TabIndex = 11;
            btnTotalizar.Text = "Totalizar";
            btnTotalizar.UseVisualStyleBackColor = false;
            btnTotalizar.Click += btnTotalizar_Click;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(txtCliente);
            groupBox5.Controls.Add(txtSub);
            groupBox5.Controls.Add(btnCliente);
            groupBox5.Controls.Add(label4);
            groupBox5.Controls.Add(label3);
            groupBox5.Font = new Font("Segoe UI Semilight", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox5.Location = new Point(21, 574);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(521, 136);
            groupBox5.TabIndex = 58;
            groupBox5.TabStop = false;
            groupBox5.Text = "Resumen";
            // 
            // txtCliente
            // 
            txtCliente.BackColor = SystemColors.GradientInactiveCaption;
            txtCliente.Enabled = false;
            txtCliente.Location = new Point(118, 85);
            txtCliente.Margin = new Padding(3, 2, 3, 2);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(279, 27);
            txtCliente.TabIndex = 20;
            // 
            // txtSub
            // 
            txtSub.BackColor = SystemColors.GradientInactiveCaption;
            txtSub.Enabled = false;
            txtSub.Location = new Point(118, 37);
            txtSub.Margin = new Padding(3, 2, 3, 2);
            txtSub.Name = "txtSub";
            txtSub.Size = new Size(279, 27);
            txtSub.TabIndex = 19;
            // 
            // btnCliente
            // 
            btnCliente.BackColor = SystemColors.GradientInactiveCaption;
            btnCliente.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCliente.Location = new Point(423, 81);
            btnCliente.Margin = new Padding(3, 4, 3, 4);
            btnCliente.Name = "btnCliente";
            btnCliente.Size = new Size(81, 34);
            btnCliente.TabIndex = 18;
            btnCliente.Text = "Buscar";
            btnCliente.UseVisualStyleBackColor = false;
            btnCliente.Click += btnCliente_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlDarkDark;
            label4.Location = new Point(30, 81);
            label4.Name = "label4";
            label4.Size = new Size(76, 28);
            label4.TabIndex = 16;
            label4.Text = "Cliente:";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlDarkDark;
            label3.Location = new Point(21, 33);
            label3.Name = "label3";
            label3.Size = new Size(91, 28);
            label3.TabIndex = 14;
            label3.Text = "Subtotal:";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmVender
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(1317, 753);
            Controls.Add(groupBox5);
            Controls.Add(btnTotalizar);
            Controls.Add(groupBox1);
            Controls.Add(label8);
            Controls.Add(label1);
            Controls.Add(gbCartera);
            Controls.Add(btnVolver);
            Name = "FrmVender";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Venta";
            FormClosed += FrmVender_FormClosed;
            Load += FrmVender_Load;
            gbCartera.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbCartera;
        private Button btnMenos;
        private Button btnMas;
        private Button btnModificar;
        private Button btnAgregar;
        private GroupBox groupBox4;
        private TextBox txtBuscarProducto;
        private RadioButton rbExistDES;
        private RadioButton rbPrecio;
        private RadioButton rbExistencias;
        private RadioButton rbCategoria;
        private DataGridView dgvProductos;
        private Button btnVolver;
        private Label label8;
        private GroupBox groupBox1;
        private Button btnQuitar;
        private DataGridView dgvCarrito;
        private Label label1;
        private Label label2;
        private Button btnTotalizar;
        private GroupBox groupBox5;
        private Label label4;
        private Label label3;
        private TextBox txtCliente;
        private TextBox txtSub;
        private Button btnCliente;
    }
}