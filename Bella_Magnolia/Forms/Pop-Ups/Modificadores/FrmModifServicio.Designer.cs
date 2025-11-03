namespace L1_GUI.Forms.Pop_Ups
{
    partial class FrmModifServicio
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
            groupBox1 = new GroupBox();
            btnCancelar = new Button();
            bntModificar = new Button();
            txtDescr = new TextBox();
            label5 = new Label();
            txtNombre = new TextBox();
            label3 = new Label();
            label11 = new Label();
            txtPrecio = new TextBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnCancelar);
            groupBox1.Controls.Add(bntModificar);
            groupBox1.Controls.Add(txtDescr);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(txtPrecio);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(46, 79);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(490, 463);
            groupBox1.TabIndex = 42;
            groupBox1.TabStop = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = SystemColors.GradientInactiveCaption;
            btnCancelar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCancelar.Location = new Point(322, 402);
            btnCancelar.Margin = new Padding(3, 2, 3, 2);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(134, 42);
            btnCancelar.TabIndex = 13;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click_1;
            // 
            // bntModificar
            // 
            bntModificar.BackColor = SystemColors.GradientInactiveCaption;
            bntModificar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            bntModificar.Location = new Point(139, 402);
            bntModificar.Margin = new Padding(3, 2, 3, 2);
            bntModificar.Name = "bntModificar";
            bntModificar.Size = new Size(134, 42);
            bntModificar.TabIndex = 7;
            bntModificar.Text = "Modificar";
            bntModificar.UseVisualStyleBackColor = false;
            bntModificar.Click += bntModificar_Click;
            // 
            // txtDescr
            // 
            txtDescr.BackColor = SystemColors.GradientInactiveCaption;
            txtDescr.Location = new Point(34, 209);
            txtDescr.Margin = new Padding(3, 2, 3, 2);
            txtDescr.MaxLength = 200;
            txtDescr.Multiline = true;
            txtDescr.Name = "txtDescr";
            txtDescr.Size = new Size(422, 172);
            txtDescr.TabIndex = 6;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(34, 170);
            label5.Name = "label5";
            label5.Size = new Size(422, 28);
            label5.TabIndex = 12;
            label5.Text = "Descripción";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtNombre.Location = new Point(139, 46);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(317, 30);
            txtNombre.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(11, 39);
            label3.Name = "label3";
            label3.Size = new Size(92, 28);
            label3.TabIndex = 7;
            label3.Text = "Nombre:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(11, 104);
            label11.Name = "label11";
            label11.Size = new Size(73, 28);
            label11.TabIndex = 9;
            label11.Text = "Precio:";
            // 
            // txtPrecio
            // 
            txtPrecio.BackColor = SystemColors.GradientInactiveCaption;
            txtPrecio.Location = new Point(139, 107);
            txtPrecio.Margin = new Padding(3, 2, 3, 2);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(317, 30);
            txtPrecio.TabIndex = 1;
            txtPrecio.Enter += txtPrecio_Enter;
            txtPrecio.Leave += txtPrecio_Leave;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(8, 9);
            label1.Name = "label1";
            label1.Size = new Size(562, 54);
            label1.TabIndex = 43;
            label1.Text = "MODIFICANDO SERVICIO";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmModifServicio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(582, 553);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "FrmModifServicio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmModifServicio";
            Load += FrmModifServicio_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnCancelar;
        private Button bntModificar;
        private TextBox txtDescr;
        private Label label5;
        private TextBox txtNombre;
        private Label label3;
        private Label label11;
        private TextBox txtPrecio;
        private Label label1;
    }
}