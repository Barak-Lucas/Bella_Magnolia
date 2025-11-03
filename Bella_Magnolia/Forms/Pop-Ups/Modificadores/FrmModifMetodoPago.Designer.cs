namespace L1_GUI.Forms.Pop_Ups.Modificadores
{
    partial class FrmModifMetodoPago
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
            groupBox1 = new GroupBox();
            txtPorcentaje = new TextBox();
            btnVolver = new Button();
            label3 = new Label();
            label2 = new Label();
            label7 = new Label();
            txtNombre = new TextBox();
            btnModificar = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(8, 9);
            label1.Name = "label1";
            label1.Size = new Size(436, 54);
            label1.TabIndex = 40;
            label1.Text = "MODIFICANDO MÉTODO";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtPorcentaje);
            groupBox1.Controls.Add(btnVolver);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(btnModificar);
            groupBox1.Location = new Point(8, 76);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(431, 270);
            groupBox1.TabIndex = 39;
            groupBox1.TabStop = false;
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
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(265, 206);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 4;
            btnVolver.Text = "Cancelar";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(232, 109);
            label3.Name = "label3";
            label3.Size = new Size(29, 28);
            label3.TabIndex = 40;
            label3.Text = "%";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 106);
            label2.Name = "label2";
            label2.Size = new Size(89, 28);
            label2.TabIndex = 38;
            label2.Text = "Recargo:";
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
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtNombre.Location = new Point(155, 43);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(244, 27);
            txtNombre.TabIndex = 1;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = SystemColors.GradientInactiveCaption;
            btnModificar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnModificar.Location = new Point(21, 206);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(134, 42);
            btnModificar.TabIndex = 3;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // FrmModifMetodoPago
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(456, 374);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "FrmModifMetodoPago";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmModifMetodoPago";
            Load += FrmModifMetodoPago_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private TextBox txtPorcentaje;
        private Button btnVolver;
        private Label label3;
        private Label label2;
        private Label label7;
        private TextBox txtNombre;
        private Button btnModificar;
    }
}