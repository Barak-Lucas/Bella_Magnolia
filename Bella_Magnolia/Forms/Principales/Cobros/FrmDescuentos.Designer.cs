namespace L1_GUI.Forms.Pop_Ups.Cobros
{
    partial class FrmDescuentos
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
            btnCrear = new Button();
            dgvDescuentos = new DataGridView();
            btnVolver = new Button();
            label1 = new Label();
            btnEliminar = new Button();
            txtNombre = new TextBox();
            groupBox1 = new GroupBox();
            label3 = new Label();
            txtPorcentaje = new TextBox();
            label2 = new Label();
            label7 = new Label();
            btnModificar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDescuentos).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnCrear
            // 
            btnCrear.BackColor = SystemColors.GradientInactiveCaption;
            btnCrear.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCrear.Location = new Point(265, 182);
            btnCrear.Margin = new Padding(3, 4, 3, 4);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(134, 42);
            btnCrear.TabIndex = 3;
            btnCrear.Text = "Crear";
            btnCrear.UseVisualStyleBackColor = false;
            btnCrear.Click += btnCrear_Click;
            // 
            // dgvDescuentos
            // 
            dgvDescuentos.AllowUserToAddRows = false;
            dgvDescuentos.AllowUserToDeleteRows = false;
            dgvDescuentos.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvDescuentos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDescuentos.GridColor = SystemColors.InactiveCaption;
            dgvDescuentos.Location = new Point(12, 105);
            dgvDescuentos.Margin = new Padding(3, 4, 3, 4);
            dgvDescuentos.Name = "dgvDescuentos";
            dgvDescuentos.ReadOnly = true;
            dgvDescuentos.RowHeadersWidth = 51;
            dgvDescuentos.Size = new Size(293, 242);
            dgvDescuentos.TabIndex = 18;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(604, 406);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 6;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(758, 54);
            label1.TabIndex = 19;
            label1.Text = "DESCUENTOS";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = SystemColors.GradientInactiveCaption;
            btnEliminar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnEliminar.Location = new Point(171, 355);
            btnEliminar.Margin = new Padding(3, 4, 3, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(134, 42);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtNombre.Location = new Point(155, 43);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(244, 27);
            txtNombre.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtPorcentaje);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(btnCrear);
            groupBox1.Location = new Point(339, 99);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(431, 248);
            groupBox1.TabIndex = 35;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nuevo descuento";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(232, 110);
            label3.Name = "label3";
            label3.Size = new Size(29, 28);
            label3.TabIndex = 40;
            label3.Text = "%";
            // 
            // txtPorcentaje
            // 
            txtPorcentaje.BackColor = SystemColors.GradientInactiveCaption;
            txtPorcentaje.Location = new Point(155, 110);
            txtPorcentaje.Margin = new Padding(3, 4, 3, 4);
            txtPorcentaje.MaxLength = 6;
            txtPorcentaje.Name = "txtPorcentaje";
            txtPorcentaje.Size = new Size(71, 27);
            txtPorcentaje.TabIndex = 2;
            txtPorcentaje.KeyPress += txtPorcentaje_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 106);
            label2.Name = "label2";
            label2.Size = new Size(114, 28);
            label2.TabIndex = 38;
            label2.Text = "Descuento:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(21, 39);
            label7.Name = "label7";
            label7.Size = new Size(92, 28);
            label7.TabIndex = 37;
            label7.Text = "Nombre:";
            // 
            // btnModificar
            // 
            btnModificar.BackColor = SystemColors.GradientInactiveCaption;
            btnModificar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnModificar.Location = new Point(12, 355);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(134, 42);
            btnModificar.TabIndex = 4;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // FrmDescuentos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(782, 484);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(dgvDescuentos);
            Controls.Add(btnVolver);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "FrmDescuentos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Descuentos";
            FormClosed += FrmDescuentos_FormClosed;
            Load += FrmDescuentos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDescuentos).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCrear;
        private DataGridView dgvDescuentos;
        private Button btnVolver;
        private Label label1;
        private Button btnEliminar;
        private TextBox txtNombre;
        private GroupBox groupBox1;
        private Label label3;
        private TextBox txtPorcentaje;
        private Label label2;
        private Label label7;
        private Button btnModificar;
    }
}