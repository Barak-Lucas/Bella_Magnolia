namespace L1_GUI.Forms.Pop_Ups.Cobros
{
    partial class FrmCobrarSeña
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
            txtSeña = new TextBox();
            label13 = new Label();
            btnVolver = new Button();
            btnCobrar = new Button();
            groupBox1 = new GroupBox();
            txtNombreCliente = new TextBox();
            label2 = new Label();
            btnBuscar = new Button();
            txtNumeroCliente = new TextBox();
            label4 = new Label();
            txtConcepto = new TextBox();
            label3 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(456, 54);
            label1.TabIndex = 169;
            label1.Text = "COBRAR SEÑA";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtSeña
            // 
            txtSeña.BackColor = SystemColors.GradientInactiveCaption;
            txtSeña.Location = new Point(130, 241);
            txtSeña.Margin = new Padding(3, 4, 3, 4);
            txtSeña.Name = "txtSeña";
            txtSeña.Size = new Size(252, 27);
            txtSeña.TabIndex = 171;
            txtSeña.KeyPress += txtSeña_KeyPress;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label13.Location = new Point(12, 240);
            label13.Name = "label13";
            label13.Size = new Size(61, 28);
            label13.TabIndex = 170;
            label13.Text = "Seña:";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(272, 319);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 168;
            btnVolver.Text = "Cancelar";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnCobrar
            // 
            btnCobrar.BackColor = SystemColors.GradientInactiveCaption;
            btnCobrar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCobrar.Location = new Point(36, 319);
            btnCobrar.Margin = new Padding(3, 4, 3, 4);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(134, 42);
            btnCobrar.TabIndex = 167;
            btnCobrar.Text = "Cobrar";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtConcepto);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtNombreCliente);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnBuscar);
            groupBox1.Controls.Add(txtNumeroCliente);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(btnVolver);
            groupBox1.Controls.Add(txtSeña);
            groupBox1.Controls.Add(btnCobrar);
            groupBox1.Location = new Point(12, 79);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(451, 382);
            groupBox1.TabIndex = 172;
            groupBox1.TabStop = false;
            // 
            // txtNombreCliente
            // 
            txtNombreCliente.BackColor = SystemColors.GradientInactiveCaption;
            txtNombreCliente.Enabled = false;
            txtNombreCliente.Location = new Point(130, 125);
            txtNombreCliente.Margin = new Padding(3, 2, 3, 2);
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.Size = new Size(252, 27);
            txtNombreCliente.TabIndex = 175;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 124);
            label2.Name = "label2";
            label2.Size = new Size(92, 28);
            label2.TabIndex = 176;
            label2.Text = "Nombre:";
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = SystemColors.GradientInactiveCaption;
            btnBuscar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnBuscar.Location = new Point(272, 61);
            btnBuscar.Margin = new Padding(3, 2, 3, 2);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(110, 37);
            btnBuscar.TabIndex = 172;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtNumeroCliente
            // 
            txtNumeroCliente.BackColor = SystemColors.GradientInactiveCaption;
            txtNumeroCliente.Enabled = false;
            txtNumeroCliente.Location = new Point(130, 65);
            txtNumeroCliente.Margin = new Padding(3, 2, 3, 2);
            txtNumeroCliente.Name = "txtNumeroCliente";
            txtNumeroCliente.Size = new Size(120, 27);
            txtNumeroCliente.TabIndex = 173;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 63);
            label4.Name = "label4";
            label4.Size = new Size(80, 28);
            label4.TabIndex = 174;
            label4.Text = "Cliente:";
            // 
            // txtConcepto
            // 
            txtConcepto.BackColor = SystemColors.GradientInactiveCaption;
            txtConcepto.Location = new Point(130, 185);
            txtConcepto.Margin = new Padding(3, 2, 3, 2);
            txtConcepto.Name = "txtConcepto";
            txtConcepto.Size = new Size(252, 27);
            txtConcepto.TabIndex = 177;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 184);
            label3.Name = "label3";
            label3.Size = new Size(104, 28);
            label3.TabIndex = 178;
            label3.Text = "Concepto:";
            // 
            // FrmCobrarSeña
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(480, 483);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "FrmCobrarSeña";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmCobrarSeña";
            Load += FrmCobrarSeña_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox txtSeña;
        private Label label13;
        private Button btnVolver;
        private Button btnCobrar;
        private GroupBox groupBox1;
        private Button btnBuscar;
        private TextBox txtNumeroCliente;
        private Label label4;
        private TextBox txtNombreCliente;
        private Label label2;
        private TextBox txtConcepto;
        private Label label3;
    }
}