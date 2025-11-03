namespace L1_GUI.Forms.Pop_Ups
{
    partial class FrmCobrarMembresia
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
            groupBox2 = new GroupBox();
            cmbCliente = new ComboBox();
            label12 = new Label();
            label11 = new Label();
            label9 = new Label();
            label7 = new Label();
            btnCobrar = new Button();
            label6 = new Label();
            btnCancel = new Button();
            label5 = new Label();
            cmbMetodo = new ComboBox();
            label10 = new Label();
            label17 = new Label();
            lblRecargo = new Label();
            label18 = new Label();
            label19 = new Label();
            cmbDto = new ComboBox();
            lblTotal = new Label();
            label20 = new Label();
            lblSubtotal = new Label();
            label21 = new Label();
            lblDescuento = new Label();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(624, 54);
            label1.TabIndex = 48;
            label1.Text = "COBRANDO MEMBRESÍA";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cmbCliente);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(btnCobrar);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(btnCancel);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(cmbMetodo);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label17);
            groupBox2.Controls.Add(lblRecargo);
            groupBox2.Controls.Add(label18);
            groupBox2.Controls.Add(label19);
            groupBox2.Controls.Add(cmbDto);
            groupBox2.Controls.Add(lblTotal);
            groupBox2.Controls.Add(label20);
            groupBox2.Controls.Add(lblSubtotal);
            groupBox2.Controls.Add(label21);
            groupBox2.Controls.Add(lblDescuento);
            groupBox2.Location = new Point(12, 66);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(624, 591);
            groupBox2.TabIndex = 195;
            groupBox2.TabStop = false;
            groupBox2.Text = "Facturación";
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(335, 48);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(210, 28);
            cmbCliente.TabIndex = 198;
            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label12.Location = new Point(71, 48);
            label12.Name = "label12";
            label12.Size = new Size(164, 23);
            label12.TabIndex = 196;
            label12.Text = "Cobro a nombre de:";
            // 
            // label11
            // 
            label11.Location = new Point(70, 462);
            label11.Name = "label11";
            label11.Size = new Size(490, 20);
            label11.TabIndex = 195;
            label11.Text = "-----------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // label9
            // 
            label9.Location = new Point(70, 402);
            label9.Name = "label9";
            label9.Size = new Size(490, 20);
            label9.TabIndex = 194;
            label9.Text = "-----------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // label7
            // 
            label7.Location = new Point(70, 342);
            label7.Name = "label7";
            label7.Size = new Size(490, 20);
            label7.TabIndex = 193;
            label7.Text = "-----------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // btnCobrar
            // 
            btnCobrar.BackColor = SystemColors.GradientInactiveCaption;
            btnCobrar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCobrar.Location = new Point(70, 527);
            btnCobrar.Margin = new Padding(3, 4, 3, 4);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(134, 42);
            btnCobrar.TabIndex = 177;
            btnCobrar.Text = "Cobrar";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // label6
            // 
            label6.Location = new Point(70, 282);
            label6.Name = "label6";
            label6.Size = new Size(490, 20);
            label6.TabIndex = 192;
            label6.Text = "-----------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = SystemColors.GradientInactiveCaption;
            btnCancel.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCancel.Location = new Point(426, 527);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(134, 42);
            btnCancel.TabIndex = 178;
            btnCancel.Text = "Cancelar";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // label5
            // 
            label5.Location = new Point(70, 222);
            label5.Name = "label5";
            label5.Size = new Size(490, 20);
            label5.TabIndex = 191;
            label5.Text = "-----------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // cmbMetodo
            // 
            cmbMetodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodo.FormattingEnabled = true;
            cmbMetodo.Location = new Point(335, 159);
            cmbMetodo.Name = "cmbMetodo";
            cmbMetodo.Size = new Size(210, 28);
            cmbMetodo.TabIndex = 176;
            cmbMetodo.SelectedIndexChanged += cmbMetodo_SelectedIndexChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label10.Location = new Point(71, 101);
            label10.Name = "label10";
            label10.Size = new Size(150, 23);
            label10.TabIndex = 179;
            label10.Text = "Aplicar descuento:";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label17.Location = new Point(70, 252);
            label17.Name = "label17";
            label17.Size = new Size(78, 23);
            label17.TabIndex = 180;
            label17.Text = "Subtotal:";
            // 
            // lblRecargo
            // 
            lblRecargo.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblRecargo.Location = new Point(382, 312);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(168, 23);
            lblRecargo.TabIndex = 188;
            lblRecargo.Text = "0%";
            lblRecargo.TextAlign = ContentAlignment.TopRight;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label18.Location = new Point(70, 432);
            label18.Name = "label18";
            label18.Size = new Size(50, 23);
            label18.TabIndex = 181;
            label18.Text = "Total:";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label19.Location = new Point(71, 312);
            label19.Name = "label19";
            label19.Size = new Size(77, 23);
            label19.TabIndex = 187;
            label19.Text = "Recargo:";
            // 
            // cmbDto
            // 
            cmbDto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDto.FormattingEnabled = true;
            cmbDto.Location = new Point(335, 100);
            cmbDto.Name = "cmbDto";
            cmbDto.Size = new Size(210, 28);
            cmbDto.TabIndex = 175;
            cmbDto.SelectedIndexChanged += cmbDto_SelectedIndexChanged;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblTotal.Location = new Point(382, 432);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(163, 23);
            lblTotal.TabIndex = 186;
            lblTotal.Text = "$0";
            lblTotal.TextAlign = ContentAlignment.TopRight;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label20.Location = new Point(71, 160);
            label20.Name = "label20";
            label20.Size = new Size(143, 23);
            label20.TabIndex = 182;
            label20.Text = "Método de pago:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblSubtotal.Location = new Point(382, 252);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(163, 23);
            lblSubtotal.TabIndex = 185;
            lblSubtotal.Text = "$0";
            lblSubtotal.TextAlign = ContentAlignment.TopRight;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label21.Location = new Point(70, 372);
            label21.Name = "label21";
            label21.Size = new Size(95, 23);
            label21.TabIndex = 183;
            label21.Text = "Descuento:";
            // 
            // lblDescuento
            // 
            lblDescuento.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblDescuento.Location = new Point(382, 372);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(168, 23);
            lblDescuento.TabIndex = 184;
            lblDescuento.Text = "0%";
            lblDescuento.TextAlign = ContentAlignment.TopRight;
            // 
            // FrmCobrarMembresia
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(648, 708);
            Controls.Add(groupBox2);
            Controls.Add(label1);
            Name = "FrmCobrarMembresia";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmCobrarMembresia";
            Load += FrmCobrarMembresia_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private GroupBox groupBox2;
        private ComboBox cmbCliente;
        private Label label12;
        private Label label11;
        private Label label9;
        private Label label7;
        private Button btnCobrar;
        private Label label6;
        private Button btnCancel;
        private Label label5;
        private ComboBox cmbMetodo;
        private Label label10;
        private Label label17;
        private Label lblRecargo;
        private Label label18;
        private Label label19;
        private ComboBox cmbDto;
        private Label lblTotal;
        private Label label20;
        private Label lblSubtotal;
        private Label label21;
        private Label lblDescuento;
    }
}