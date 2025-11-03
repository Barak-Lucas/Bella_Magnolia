namespace L1_GUI.Forms.Principales.Base_de_Datos
{
    partial class FrmBitacora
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
            groupBox1 = new GroupBox();
            rbTodo = new RadioButton();
            rbBack = new RadioButton();
            rbRestore = new RadioButton();
            dgvBitacora = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBitacora).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(399, 468);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 17;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(538, 54);
            label1.TabIndex = 16;
            label1.Text = "BITÁCORA";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbTodo);
            groupBox1.Controls.Add(rbBack);
            groupBox1.Controls.Add(rbRestore);
            groupBox1.Controls.Add(dgvBitacora);
            groupBox1.Location = new Point(12, 83);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(538, 357);
            groupBox1.TabIndex = 18;
            groupBox1.TabStop = false;
            // 
            // rbTodo
            // 
            rbTodo.AutoSize = true;
            rbTodo.Location = new Point(413, 295);
            rbTodo.Margin = new Padding(3, 4, 3, 4);
            rbTodo.Name = "rbTodo";
            rbTodo.Size = new Size(64, 24);
            rbTodo.TabIndex = 15;
            rbTodo.TabStop = true;
            rbTodo.Text = "Todo";
            rbTodo.UseVisualStyleBackColor = true;
            rbTodo.CheckedChanged += rbTodo_CheckedChanged;
            // 
            // rbBack
            // 
            rbBack.AutoSize = true;
            rbBack.Location = new Point(46, 295);
            rbBack.Margin = new Padding(3, 4, 3, 4);
            rbBack.Name = "rbBack";
            rbBack.Size = new Size(118, 24);
            rbBack.TabIndex = 13;
            rbBack.TabStop = true;
            rbBack.Text = "Solo backups";
            rbBack.UseVisualStyleBackColor = true;
            rbBack.CheckedChanged += rbBack_CheckedChanged;
            // 
            // rbRestore
            // 
            rbRestore.AutoSize = true;
            rbRestore.Location = new Point(228, 295);
            rbRestore.Margin = new Padding(3, 4, 3, 4);
            rbRestore.Name = "rbRestore";
            rbRestore.Size = new Size(116, 24);
            rbRestore.TabIndex = 14;
            rbRestore.TabStop = true;
            rbRestore.Text = "Solo restores";
            rbRestore.UseVisualStyleBackColor = true;
            rbRestore.CheckedChanged += rbRestore_CheckedChanged;
            // 
            // dgvBitacora
            // 
            dgvBitacora.AllowUserToAddRows = false;
            dgvBitacora.AllowUserToDeleteRows = false;
            dgvBitacora.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvBitacora.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBitacora.GridColor = SystemColors.InactiveCaption;
            dgvBitacora.Location = new Point(20, 36);
            dgvBitacora.Margin = new Padding(3, 4, 3, 4);
            dgvBitacora.Name = "dgvBitacora";
            dgvBitacora.ReadOnly = true;
            dgvBitacora.RowHeadersWidth = 51;
            dgvBitacora.Size = new Size(501, 231);
            dgvBitacora.TabIndex = 12;
            // 
            // FrmBitacora
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(562, 533);
            Controls.Add(btnVolver);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "FrmBitacora";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmBitacora";
            FormClosed += FrmBitacora_FormClosed;
            Load += FrmBitacora_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBitacora).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnVolver;
        private Label label1;
        private GroupBox groupBox1;
        private DataGridView dgvBitacora;
        private RadioButton rbTodo;
        private RadioButton rbBack;
        private RadioButton rbRestore;
    }
}