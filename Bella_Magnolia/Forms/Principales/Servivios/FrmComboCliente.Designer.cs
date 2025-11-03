namespace L1_GUI.Forms.Principales.Servivios
{
    partial class FrmComboCliente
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
            label1 = new Label();
            dgvClientes = new DataGridView();
            txtNumero = new TextBox();
            label2 = new Label();
            lbEstadoCombo = new ListBox();
            label3 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            txtBuscarPorNombre = new TextBox();
            btnRemover = new Button();
            btnOtorgar = new Button();
            txtNombre = new TextBox();
            label4 = new Label();
            btnVolver = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(1061, 53);
            label1.TabIndex = 44;
            label1.Text = "COMBOS DE CLIENTES V.I.P.";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvClientes.ColumnHeadersHeight = 29;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvClientes.GridColor = SystemColors.InactiveCaption;
            dgvClientes.Location = new Point(22, 117);
            dgvClientes.Margin = new Padding(3, 2, 3, 2);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersWidth = 51;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(477, 193);
            dgvClientes.TabIndex = 57;
            dgvClientes.CellClick += dgvClientes_CellClick;
            // 
            // txtNumero
            // 
            txtNumero.BackColor = SystemColors.GradientInactiveCaption;
            txtNumero.Enabled = false;
            txtNumero.Location = new Point(778, 49);
            txtNumero.Margin = new Padding(3, 2, 3, 2);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(128, 27);
            txtNumero.TabIndex = 58;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(568, 45);
            label2.Name = "label2";
            label2.Size = new Size(190, 28);
            label2.TabIndex = 59;
            label2.Text = "Número de combo:";
            // 
            // lbEstadoCombo
            // 
            lbEstadoCombo.BackColor = SystemColors.GradientInactiveCaption;
            lbEstadoCombo.FormattingEnabled = true;
            lbEstadoCombo.Location = new Point(778, 199);
            lbEstadoCombo.Name = "lbEstadoCombo";
            lbEstadoCombo.Size = new Size(255, 124);
            lbEstadoCombo.TabIndex = 60;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(568, 199);
            label3.Name = "label3";
            label3.Size = new Size(175, 28);
            label3.TabIndex = 61;
            label3.Text = "Estado de combo:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(btnRemover);
            groupBox1.Controls.Add(btnOtorgar);
            groupBox1.Controls.Add(txtNumero);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(dgvClientes);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(lbEstadoCombo);
            groupBox1.Location = new Point(12, 77);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1061, 390);
            groupBox1.TabIndex = 62;
            groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtBuscarPorNombre);
            groupBox2.Font = new Font("Segoe UI Semilight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(22, 40);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(244, 72);
            groupBox2.TabIndex = 70;
            groupBox2.TabStop = false;
            groupBox2.Text = "Buscar:";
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
            // btnRemover
            // 
            btnRemover.BackColor = SystemColors.GradientInactiveCaption;
            btnRemover.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnRemover.Location = new Point(345, 330);
            btnRemover.Margin = new Padding(3, 4, 3, 4);
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(154, 42);
            btnRemover.TabIndex = 69;
            btnRemover.Text = "Remover combo";
            btnRemover.UseVisualStyleBackColor = false;
            btnRemover.Click += btnRemover_Click;
            // 
            // btnOtorgar
            // 
            btnOtorgar.BackColor = SystemColors.GradientInactiveCaption;
            btnOtorgar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnOtorgar.Location = new Point(22, 330);
            btnOtorgar.Margin = new Padding(3, 4, 3, 4);
            btnOtorgar.Name = "btnOtorgar";
            btnOtorgar.Size = new Size(154, 42);
            btnOtorgar.TabIndex = 68;
            btnOtorgar.Text = "Otorgar combo";
            btnOtorgar.UseVisualStyleBackColor = false;
            btnOtorgar.Click += btnOtorgar_Click;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtNombre.Enabled = false;
            txtNombre.Location = new Point(778, 117);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(255, 27);
            txtNombre.TabIndex = 62;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(568, 113);
            label4.Name = "label4";
            label4.Size = new Size(195, 28);
            label4.TabIndex = 63;
            label4.Text = "Nombre del combo:";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(911, 498);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 69;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // FrmComboCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(1085, 553);
            Controls.Add(btnVolver);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "FrmComboCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Combos de clientes";
            FormClosed += FrmComboCliente_FormClosed;
            Load += FrmComboCliente_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private DataGridView dgvClientes;
        private TextBox txtNumero;
        private Label label2;
        private ListBox lbEstadoCombo;
        private Label label3;
        private GroupBox groupBox1;
        private TextBox txtNombre;
        private Label label4;
        private Button btnRemover;
        private Button btnOtorgar;
        private Button btnVolver;
        private GroupBox groupBox2;
        private TextBox txtBuscarPorNombre;
    }
}