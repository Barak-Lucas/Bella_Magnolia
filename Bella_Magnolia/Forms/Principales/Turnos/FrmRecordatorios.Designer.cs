namespace L1_GUI.Forms.Principales.Turnos
{
    partial class FrmRecordatorios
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
            btnRe_Enviar = new Button();
            btnVolver = new Button();
            dgvRecordatorios = new DataGridView();
            label8 = new Label();
            groupBox1 = new GroupBox();
            btnEnviarSeleccion = new Button();
            btnEnviarPendientes = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRecordatorios).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnRe_Enviar
            // 
            btnRe_Enviar.BackColor = SystemColors.GradientInactiveCaption;
            btnRe_Enviar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnRe_Enviar.Location = new Point(529, 351);
            btnRe_Enviar.Margin = new Padding(3, 4, 3, 4);
            btnRe_Enviar.Name = "btnRe_Enviar";
            btnRe_Enviar.Size = new Size(162, 55);
            btnRe_Enviar.TabIndex = 15;
            btnRe_Enviar.Text = "Re-enviar todos";
            btnRe_Enviar.UseVisualStyleBackColor = false;
            btnRe_Enviar.Click += Re_EnviarTodos_Click;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(569, 572);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 14;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // dgvRecordatorios
            // 
            dgvRecordatorios.AllowUserToAddRows = false;
            dgvRecordatorios.AllowUserToDeleteRows = false;
            dgvRecordatorios.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvRecordatorios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecordatorios.GridColor = SystemColors.InactiveCaption;
            dgvRecordatorios.Location = new Point(21, 44);
            dgvRecordatorios.Margin = new Padding(3, 4, 3, 4);
            dgvRecordatorios.Name = "dgvRecordatorios";
            dgvRecordatorios.ReadOnly = true;
            dgvRecordatorios.RowHeadersWidth = 51;
            dgvRecordatorios.Size = new Size(670, 286);
            dgvRecordatorios.TabIndex = 13;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 9);
            label8.Name = "label8";
            label8.Size = new Size(702, 54);
            label8.TabIndex = 45;
            label8.Text = "RECORDATORIOS";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnEnviarSeleccion);
            groupBox1.Controls.Add(btnEnviarPendientes);
            groupBox1.Controls.Add(btnRe_Enviar);
            groupBox1.Controls.Add(dgvRecordatorios);
            groupBox1.Location = new Point(12, 86);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(702, 437);
            groupBox1.TabIndex = 46;
            groupBox1.TabStop = false;
            // 
            // btnEnviarSeleccion
            // 
            btnEnviarSeleccion.BackColor = SystemColors.GradientInactiveCaption;
            btnEnviarSeleccion.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnEnviarSeleccion.Location = new Point(281, 351);
            btnEnviarSeleccion.Margin = new Padding(3, 4, 3, 4);
            btnEnviarSeleccion.Name = "btnEnviarSeleccion";
            btnEnviarSeleccion.Size = new Size(162, 55);
            btnEnviarSeleccion.TabIndex = 17;
            btnEnviarSeleccion.Text = "Enviar selección";
            btnEnviarSeleccion.UseVisualStyleBackColor = false;
            btnEnviarSeleccion.Click += btnEnviarSeleccion_Click;
            // 
            // btnEnviarPendientes
            // 
            btnEnviarPendientes.BackColor = SystemColors.GradientInactiveCaption;
            btnEnviarPendientes.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnEnviarPendientes.Location = new Point(21, 351);
            btnEnviarPendientes.Margin = new Padding(3, 4, 3, 4);
            btnEnviarPendientes.Name = "btnEnviarPendientes";
            btnEnviarPendientes.Size = new Size(162, 55);
            btnEnviarPendientes.TabIndex = 16;
            btnEnviarPendientes.Text = "Enviar pendientes";
            btnEnviarPendientes.UseVisualStyleBackColor = false;
            btnEnviarPendientes.Click += EnviarPendientes_Click;
            // 
            // FrmRecordatorios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(726, 653);
            Controls.Add(label8);
            Controls.Add(btnVolver);
            Controls.Add(groupBox1);
            Name = "FrmRecordatorios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmRecordatorios";
            Load += FrmRecordatorios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRecordatorios).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnRe_Enviar;
        private Button btnVolver;
        private DataGridView dgvRecordatorios;
        private Label label8;
        private GroupBox groupBox1;
        private Button btnEnviarPendientes;
        private Button btnEnviarSeleccion;
    }
}