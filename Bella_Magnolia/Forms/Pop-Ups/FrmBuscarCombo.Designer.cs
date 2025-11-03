namespace L1_GUI.Forms.Pop_Ups
{
    partial class FrmBuscarCombo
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
            btnSeleccionar = new Button();
            btnVolver = new Button();
            label1 = new Label();
            groupBox3 = new GroupBox();
            dgvCombos = new DataGridView();
            label5 = new Label();
            label3 = new Label();
            lbServiciosCombo = new ListBox();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCombos).BeginInit();
            SuspendLayout();
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.BackColor = SystemColors.GradientInactiveCaption;
            btnSeleccionar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnSeleccionar.Location = new Point(515, 234);
            btnSeleccionar.Margin = new Padding(3, 4, 3, 4);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new Size(134, 42);
            btnSeleccionar.TabIndex = 39;
            btnSeleccionar.Text = "Seleccionar";
            btnSeleccionar.UseVisualStyleBackColor = false;
            btnSeleccionar.Click += btnSeleccionar_Click;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(527, 498);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 40;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(670, 102);
            label1.TabIndex = 45;
            label1.Text = "OTORGANDO COMBO V.I.P. A ";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnSeleccionar);
            groupBox3.Controls.Add(dgvCombos);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(lbServiciosCombo);
            groupBox3.Location = new Point(12, 114);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(665, 364);
            groupBox3.TabIndex = 52;
            groupBox3.TabStop = false;
            // 
            // dgvCombos
            // 
            dgvCombos.AllowUserToAddRows = false;
            dgvCombos.AllowUserToDeleteRows = false;
            dgvCombos.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvCombos.ColumnHeadersHeight = 29;
            dgvCombos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCombos.GridColor = SystemColors.InactiveCaption;
            dgvCombos.Location = new Point(43, 52);
            dgvCombos.Margin = new Padding(3, 2, 3, 2);
            dgvCombos.Name = "dgvCombos";
            dgvCombos.ReadOnly = true;
            dgvCombos.RowHeadersWidth = 51;
            dgvCombos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCombos.Size = new Size(304, 224);
            dgvCombos.TabIndex = 56;
            dgvCombos.CellClick += dgvCombos_CellClick;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI Light", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(43, 22);
            label5.Name = "label5";
            label5.Size = new Size(304, 28);
            label5.TabIndex = 59;
            label5.Text = "Combos";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI Light", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(414, 22);
            label3.Name = "label3";
            label3.Size = new Size(235, 28);
            label3.TabIndex = 58;
            label3.Text = "Servicios del combo";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbServiciosCombo
            // 
            lbServiciosCombo.BackColor = SystemColors.GradientInactiveCaption;
            lbServiciosCombo.FormattingEnabled = true;
            lbServiciosCombo.Location = new Point(414, 52);
            lbServiciosCombo.Name = "lbServiciosCombo";
            lbServiciosCombo.Size = new Size(235, 124);
            lbServiciosCombo.TabIndex = 57;
            // 
            // FrmBuscarCombo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(694, 553);
            Controls.Add(btnVolver);
            Controls.Add(groupBox3);
            Controls.Add(label1);
            Name = "FrmBuscarCombo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Buscar combo";
            Load += FrmBuscarCombo_Load;
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCombos).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button btnSeleccionar;
        private Button btnVolver;
        private Label label1;
        private GroupBox groupBox3;
        private DataGridView dgvCombos;
        private Label label5;
        private Label label3;
        private ListBox lbServiciosCombo;
    }
}