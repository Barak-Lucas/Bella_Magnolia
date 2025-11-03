namespace L1_GUI.Forms.Principales
{
    partial class FrmCobro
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
            label1 = new Label();
            gbCartera = new GroupBox();
            btnCobrarSeña = new Button();
            btnCobrar = new Button();
            dgvCobrosPendientes = new DataGridView();
            gbCartera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCobrosPendientes).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(669, 674);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 16;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(811, 54);
            label1.TabIndex = 13;
            label1.Text = "COBROS PENDIENTES ";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbCartera
            // 
            gbCartera.Controls.Add(btnCobrarSeña);
            gbCartera.Controls.Add(btnCobrar);
            gbCartera.Controls.Add(dgvCobrosPendientes);
            gbCartera.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbCartera.Location = new Point(12, 82);
            gbCartera.Margin = new Padding(3, 4, 3, 4);
            gbCartera.Name = "gbCartera";
            gbCartera.Padding = new Padding(3, 4, 3, 4);
            gbCartera.Size = new Size(811, 552);
            gbCartera.TabIndex = 14;
            gbCartera.TabStop = false;
            // 
            // btnCobrarSeña
            // 
            btnCobrarSeña.BackColor = SystemColors.GradientInactiveCaption;
            btnCobrarSeña.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCobrarSeña.Location = new Point(27, 465);
            btnCobrarSeña.Margin = new Padding(3, 4, 3, 4);
            btnCobrarSeña.Name = "btnCobrarSeña";
            btnCobrarSeña.Size = new Size(160, 42);
            btnCobrarSeña.TabIndex = 18;
            btnCobrarSeña.Text = "Cobrar seña";
            btnCobrarSeña.UseVisualStyleBackColor = false;
            btnCobrarSeña.Click += btnCobrarSeña_Click;
            // 
            // btnCobrar
            // 
            btnCobrar.BackColor = SystemColors.GradientInactiveCaption;
            btnCobrar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCobrar.Location = new Point(631, 465);
            btnCobrar.Margin = new Padding(3, 4, 3, 4);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(160, 42);
            btnCobrar.TabIndex = 17;
            btnCobrar.Text = "Cobrar servicios";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // dgvCobrosPendientes
            // 
            dgvCobrosPendientes.AllowUserToAddRows = false;
            dgvCobrosPendientes.AllowUserToDeleteRows = false;
            dgvCobrosPendientes.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvCobrosPendientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCobrosPendientes.GridColor = SystemColors.InactiveCaption;
            dgvCobrosPendientes.Location = new Point(27, 51);
            dgvCobrosPendientes.Margin = new Padding(3, 4, 3, 4);
            dgvCobrosPendientes.Name = "dgvCobrosPendientes";
            dgvCobrosPendientes.ReadOnly = true;
            dgvCobrosPendientes.RowHeadersWidth = 51;
            dgvCobrosPendientes.Size = new Size(764, 372);
            dgvCobrosPendientes.TabIndex = 0;
            // 
            // FrmCobro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(840, 753);
            Controls.Add(btnVolver);
            Controls.Add(label1);
            Controls.Add(gbCartera);
            Name = "FrmCobro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cobros";
            FormClosed += FrmCobro_FormClosed;
            Load += FrmCobro_Load;
            gbCartera.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCobrosPendientes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnVolver;
        private Label label1;
        private GroupBox gbCartera;
        private Button btnCobrar;
        private DataGridView dgvCobrosPendientes;
        private Button btnCobrarSeña;
    }
}