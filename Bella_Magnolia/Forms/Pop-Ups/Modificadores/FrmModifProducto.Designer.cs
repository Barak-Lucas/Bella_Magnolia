namespace L1_GUI.Forms.Pop_Ups.Modificadores
{
    partial class FrmModifProducto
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
            groupBox1 = new GroupBox();
            label3 = new Label();
            txtPrecio = new TextBox();
            btnCancelar = new Button();
            btnModificar = new Button();
            cmbCategoria = new ComboBox();
            label1 = new Label();
            label4 = new Label();
            txtDesc = new TextBox();
            lblCumple = new Label();
            txtNombre = new TextBox();
            label5 = new Label();
            txtCodigo = new TextBox();
            label2 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 9);
            label8.Name = "label8";
            label8.Size = new Size(516, 54);
            label8.TabIndex = 56;
            label8.Text = "MODIFICANDO PRODUCTO";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtPrecio);
            groupBox1.Controls.Add(btnCancelar);
            groupBox1.Controls.Add(btnModificar);
            groupBox1.Controls.Add(cmbCategoria);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtDesc);
            groupBox1.Controls.Add(lblCumple);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtCodigo);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(22, 84);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(496, 540);
            groupBox1.TabIndex = 55;
            groupBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(24, 54);
            label3.Name = "label3";
            label3.Size = new Size(73, 28);
            label3.TabIndex = 156;
            label3.Text = "Precio:";
            // 
            // txtPrecio
            // 
            txtPrecio.BackColor = SystemColors.GradientInactiveCaption;
            txtPrecio.Font = new Font("Segoe UI", 10.2F);
            txtPrecio.Location = new Point(165, 57);
            txtPrecio.Margin = new Padding(3, 2, 3, 2);
            txtPrecio.MaxLength = 20;
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(301, 30);
            txtPrecio.TabIndex = 1;
            txtPrecio.KeyPress += txtPrecio_KeyPress;
            txtPrecio.Leave += txtPrecio_Leave;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = SystemColors.GradientInactiveCaption;
            btnCancelar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCancelar.Location = new Point(332, 463);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(134, 42);
            btnCancelar.TabIndex = 54;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = SystemColors.GradientInactiveCaption;
            btnModificar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnModificar.Location = new Point(62, 463);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(134, 42);
            btnModificar.TabIndex = 6;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.ItemHeight = 23;
            cmbCategoria.Location = new Point(165, 247);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(301, 31);
            cmbCategoria.TabIndex = 152;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(24, 248);
            label1.Name = "label1";
            label1.Size = new Size(103, 28);
            label1.TabIndex = 151;
            label1.Text = "Categoría:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(24, 183);
            label4.Name = "label4";
            label4.Size = new Size(92, 28);
            label4.TabIndex = 148;
            label4.Text = "Nombre:";
            // 
            // txtDesc
            // 
            txtDesc.BackColor = SystemColors.GradientInactiveCaption;
            txtDesc.Font = new Font("Segoe UI", 10.2F);
            txtDesc.Location = new Point(165, 322);
            txtDesc.Margin = new Padding(3, 2, 3, 2);
            txtDesc.Multiline = true;
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(301, 91);
            txtDesc.TabIndex = 5;
            txtDesc.UseSystemPasswordChar = true;
            // 
            // lblCumple
            // 
            lblCumple.AutoSize = true;
            lblCumple.Location = new Point(21, 537);
            lblCumple.Name = "lblCumple";
            lblCumple.Size = new Size(0, 23);
            lblCumple.TabIndex = 57;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtNombre.Font = new Font("Segoe UI", 10.2F);
            txtNombre.Location = new Point(165, 186);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.MaxLength = 20;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(301, 30);
            txtNombre.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(24, 118);
            label5.Name = "label5";
            label5.Size = new Size(82, 28);
            label5.TabIndex = 49;
            label5.Text = "Código:";
            // 
            // txtCodigo
            // 
            txtCodigo.BackColor = SystemColors.GradientInactiveCaption;
            txtCodigo.Font = new Font("Segoe UI", 10.2F);
            txtCodigo.Location = new Point(165, 121);
            txtCodigo.Margin = new Padding(3, 2, 3, 2);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(301, 30);
            txtCodigo.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(24, 319);
            label2.Name = "label2";
            label2.Size = new Size(122, 28);
            label2.TabIndex = 47;
            label2.Text = "Descripción:";
            // 
            // FrmModifProducto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(540, 670);
            Controls.Add(label8);
            Controls.Add(groupBox1);
            Name = "FrmModifProducto";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Modificar producto";
            Load += FrmModifProducto_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label8;
        private GroupBox groupBox1;
        private Label label3;
        private TextBox txtPrecio;
        private Button btnCancelar;
        private Button btnModificar;
        private ComboBox cmbCategoria;
        private Label label1;
        private Label label4;
        private TextBox txtDesc;
        private Label lblCumple;
        private TextBox txtNombre;
        private Label label5;
        private TextBox txtCodigo;
        private Label label2;
    }
}