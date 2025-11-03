namespace L1_GUI.Forms.Principales.Base_de_Datos
{
    partial class FrmCrearBackup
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
            btnVolver = new Button();
            dgvBackups = new DataGridView();
            groupBox1 = new GroupBox();
            txtCrear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBackups).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(538, 54);
            label1.TabIndex = 2;
            label1.Text = "CREAR BACKUP";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(399, 468);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 13;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // dgvBackups
            // 
            dgvBackups.AllowUserToAddRows = false;
            dgvBackups.AllowUserToDeleteRows = false;
            dgvBackups.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvBackups.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBackups.GridColor = SystemColors.InactiveCaption;
            dgvBackups.Location = new Point(20, 36);
            dgvBackups.Margin = new Padding(3, 4, 3, 4);
            dgvBackups.Name = "dgvBackups";
            dgvBackups.ReadOnly = true;
            dgvBackups.RowHeadersWidth = 51;
            dgvBackups.Size = new Size(501, 293);
            dgvBackups.TabIndex = 12;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvBackups);
            groupBox1.Location = new Point(12, 83);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(538, 357);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            // 
            // txtCrear
            // 
            txtCrear.BackColor = SystemColors.GradientInactiveCaption;
            txtCrear.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            txtCrear.Location = new Point(32, 468);
            txtCrear.Margin = new Padding(3, 4, 3, 4);
            txtCrear.Name = "txtCrear";
            txtCrear.Size = new Size(134, 42);
            txtCrear.TabIndex = 15;
            txtCrear.Text = "Crear backup";
            txtCrear.UseVisualStyleBackColor = false;
            txtCrear.Click += txtCrear_Click;
            // 
            // FrmCrearBackup
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(562, 533);
            Controls.Add(txtCrear);
            Controls.Add(btnVolver);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "FrmCrearBackup";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmCrearBackup";
            FormClosed += FrmCrearBackup_FormClosed;
            Load += FrmCrearBackup_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBackups).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button btnVolver;
        private DataGridView dgvBackups;
        private GroupBox groupBox1;
        private Button txtCrear;
    }
}