namespace L1_GUI.Forms.Principales.Venta
{
    partial class FrmCategorias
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
            label4 = new Label();
            txtNombre = new TextBox();
            dgvCats = new DataGridView();
            btnDarDeAlta = new Button();
            btnVolver = new Button();
            btnModificar = new Button();
            btnBaja = new Button();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvCats).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(17, 9);
            label8.Name = "label8";
            label8.Size = new Size(457, 54);
            label8.TabIndex = 155;
            label8.Text = "CATEGORÍAS";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 50);
            label4.Name = "label4";
            label4.Size = new Size(92, 28);
            label4.TabIndex = 156;
            label4.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtNombre.Font = new Font("Segoe UI", 10.2F);
            txtNombre.Location = new Point(121, 52);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.MaxLength = 20;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(301, 30);
            txtNombre.TabIndex = 150;
            // 
            // dgvCats
            // 
            dgvCats.AllowUserToAddRows = false;
            dgvCats.AllowUserToDeleteRows = false;
            dgvCats.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvCats.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCats.GridColor = SystemColors.InactiveCaption;
            dgvCats.Location = new Point(121, 172);
            dgvCats.Margin = new Padding(3, 4, 3, 4);
            dgvCats.MultiSelect = false;
            dgvCats.Name = "dgvCats";
            dgvCats.ReadOnly = true;
            dgvCats.RowHeadersWidth = 51;
            dgvCats.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCats.Size = new Size(301, 198);
            dgvCats.TabIndex = 149;
            // 
            // btnDarDeAlta
            // 
            btnDarDeAlta.BackColor = SystemColors.GradientInactiveCaption;
            btnDarDeAlta.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnDarDeAlta.Location = new Point(290, 102);
            btnDarDeAlta.Margin = new Padding(3, 4, 3, 4);
            btnDarDeAlta.Name = "btnDarDeAlta";
            btnDarDeAlta.Size = new Size(132, 42);
            btnDarDeAlta.TabIndex = 151;
            btnDarDeAlta.Text = "Dar de alta";
            btnDarDeAlta.UseVisualStyleBackColor = false;
            btnDarDeAlta.Click += btnDarDeAlta_Click;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(288, 489);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 154;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click_1;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = SystemColors.GradientInactiveCaption;
            btnModificar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnModificar.Location = new Point(288, 378);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(134, 42);
            btnModificar.TabIndex = 153;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnBaja
            // 
            btnBaja.BackColor = SystemColors.GradientInactiveCaption;
            btnBaja.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnBaja.Location = new Point(121, 378);
            btnBaja.Margin = new Padding(3, 4, 3, 4);
            btnBaja.Name = "btnBaja";
            btnBaja.Size = new Size(134, 42);
            btnBaja.TabIndex = 152;
            btnBaja.Text = "Dar de baja";
            btnBaja.UseVisualStyleBackColor = false;
            btnBaja.Click += btnBaja_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvCats);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnBaja);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(btnModificar);
            groupBox1.Controls.Add(btnVolver);
            groupBox1.Controls.Add(btnDarDeAlta);
            groupBox1.Location = new Point(17, 66);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(456, 568);
            groupBox1.TabIndex = 157;
            groupBox1.TabStop = false;
            // 
            // FrmCategorias
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(486, 653);
            Controls.Add(label8);
            Controls.Add(groupBox1);
            Name = "FrmCategorias";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Categorías";
            Load += FrmCategorias_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCats).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label8;
        private Label label4;
        private TextBox txtNombre;
        private DataGridView dgvCats;
        private Button btnDarDeAlta;
        private Button btnVolver;
        private Button btnModificar;
        private Button btnBaja;
        private GroupBox groupBox1;
    }
}