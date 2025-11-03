namespace L1_GUI.Forms.Pop_Ups
{
    partial class FrmBuscarCliente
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
            dgvClientes = new DataGridView();
            btnSeleccionar = new Button();
            btnVolver = new Button();
            txtBuscarPorNombre = new TextBox();
            label7 = new Label();
            btnNuevoCliente = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(-1, -1);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersWidth = 51;
            dgvClientes.Size = new Size(786, 360);
            dgvClientes.TabIndex = 0;
            dgvClientes.CellDoubleClick += dgvClientes_CellDoubleClick;
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.BackColor = SystemColors.GradientInactiveCaption;
            btnSeleccionar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnSeleccionar.Location = new Point(474, 382);
            btnSeleccionar.Margin = new Padding(3, 4, 3, 4);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new Size(134, 42);
            btnSeleccionar.TabIndex = 31;
            btnSeleccionar.Text = "Seleccionar";
            btnSeleccionar.UseVisualStyleBackColor = false;
            btnSeleccionar.Click += btnSeleccionar_Click;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(636, 382);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 32;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // txtBuscarPorNombre
            // 
            txtBuscarPorNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtBuscarPorNombre.Location = new Point(93, 391);
            txtBuscarPorNombre.Margin = new Padding(3, 4, 3, 4);
            txtBuscarPorNombre.Name = "txtBuscarPorNombre";
            txtBuscarPorNombre.Size = new Size(182, 27);
            txtBuscarPorNombre.TabIndex = 33;
            txtBuscarPorNombre.TextChanged += txtBuscarPorNombre_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(10, 387);
            label7.Name = "label7";
            label7.Size = new Size(77, 28);
            label7.TabIndex = 36;
            label7.Text = "Buscar:";
            // 
            // btnNuevoCliente
            // 
            btnNuevoCliente.BackColor = SystemColors.GradientInactiveCaption;
            btnNuevoCliente.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnNuevoCliente.Location = new Point(313, 382);
            btnNuevoCliente.Margin = new Padding(3, 4, 3, 4);
            btnNuevoCliente.Name = "btnNuevoCliente";
            btnNuevoCliente.Size = new Size(134, 42);
            btnNuevoCliente.TabIndex = 37;
            btnNuevoCliente.Text = "Nuevo cliente";
            btnNuevoCliente.UseVisualStyleBackColor = false;
            btnNuevoCliente.Click += btnNuevoCliente_Click;
            // 
            // FrmBuscarCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(782, 453);
            Controls.Add(btnNuevoCliente);
            Controls.Add(label7);
            Controls.Add(txtBuscarPorNombre);
            Controls.Add(btnSeleccionar);
            Controls.Add(btnVolver);
            Controls.Add(dgvClientes);
            Name = "FrmBuscarCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmBuscarCliente";
            Load += FrmBuscarCliente_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvClientes;
        private Button btnSeleccionar;
        private Button btnVolver;
        private TextBox txtBuscarPorNombre;
        private Label label7;
        private Button btnNuevoCliente;
    }
}