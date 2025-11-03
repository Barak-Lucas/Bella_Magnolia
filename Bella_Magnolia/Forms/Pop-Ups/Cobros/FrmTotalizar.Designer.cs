namespace L1_GUI.Forms.Pop_Ups
{
    partial class FrmTotalizar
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
            lblCombo = new Label();
            label16 = new Label();
            label15 = new Label();
            btnCobrar = new Button();
            btnVolver = new Button();
            cmbCliente = new ComboBox();
            label12 = new Label();
            label11 = new Label();
            label9 = new Label();
            label7 = new Label();
            label6 = new Label();
            label14 = new Label();
            txtSeña = new TextBox();
            label13 = new Label();
            lblRecargo = new Label();
            label8 = new Label();
            lblTotal = new Label();
            lblSubtotal = new Label();
            lblDescuento = new Label();
            label5 = new Label();
            label4 = new Label();
            cmbDto = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label10 = new Label();
            cmbMetodos = new ComboBox();
            groupBox2 = new GroupBox();
            dgvCobro = new DataGridView();
            groupBox3 = new GroupBox();
            btbConsumir = new Button();
            lblNoEs = new Label();
            dgvCombo = new DataGridView();
            lblSinCombo = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCobro).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCombo).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(1155, 54);
            label1.TabIndex = 14;
            label1.Text = "Cobrando ";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblCombo);
            groupBox1.Controls.Add(label16);
            groupBox1.Controls.Add(label15);
            groupBox1.Controls.Add(btnCobrar);
            groupBox1.Controls.Add(btnVolver);
            groupBox1.Location = new Point(593, 66);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(574, 675);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "Facturación";
            // 
            // lblCombo
            // 
            lblCombo.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblCombo.Location = new Point(370, 355);
            lblCombo.Name = "lblCombo";
            lblCombo.Size = new Size(163, 23);
            lblCombo.TabIndex = 203;
            lblCombo.Text = "$0";
            lblCombo.TextAlign = ContentAlignment.TopRight;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label16.Location = new Point(59, 355);
            label16.Name = "label16";
            label16.Size = new Size(70, 23);
            label16.TabIndex = 202;
            label16.Text = "Combo:";
            // 
            // label15
            // 
            label15.Location = new Point(58, 323);
            label15.Name = "label15";
            label15.Size = new Size(490, 20);
            label15.TabIndex = 201;
            label15.Text = "-----------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // btnCobrar
            // 
            btnCobrar.BackColor = SystemColors.GradientInactiveCaption;
            btnCobrar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCobrar.Location = new Point(58, 615);
            btnCobrar.Margin = new Padding(3, 4, 3, 4);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(134, 42);
            btnCobrar.TabIndex = 177;
            btnCobrar.Text = "Cobrar";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click_1;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(404, 615);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 178;
            btnVolver.Text = "Cancelar";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click_1;
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(916, 95);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(210, 28);
            cmbCliente.TabIndex = 198;
            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged_1;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label12.Location = new Point(652, 95);
            label12.Name = "label12";
            label12.Size = new Size(164, 23);
            label12.TabIndex = 196;
            label12.Text = "Cobro a nombre de:";
            // 
            // label11
            // 
            label11.Location = new Point(651, 634);
            label11.Name = "label11";
            label11.Size = new Size(490, 20);
            label11.TabIndex = 195;
            label11.Text = "-----------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // label9
            // 
            label9.Location = new Point(651, 574);
            label9.Name = "label9";
            label9.Size = new Size(490, 20);
            label9.TabIndex = 194;
            label9.Text = "-----------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // label7
            // 
            label7.Location = new Point(651, 514);
            label7.Name = "label7";
            label7.Size = new Size(490, 20);
            label7.TabIndex = 193;
            label7.Text = "-----------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // label6
            // 
            label6.Location = new Point(651, 454);
            label6.Name = "label6";
            label6.Size = new Size(490, 20);
            label6.TabIndex = 192;
            label6.Text = "-----------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // label14
            // 
            label14.Location = new Point(651, 327);
            label14.Name = "label14";
            label14.Size = new Size(490, 20);
            label14.TabIndex = 191;
            label14.Text = "-----------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // txtSeña
            // 
            txtSeña.BackColor = SystemColors.GradientInactiveCaption;
            txtSeña.Enabled = false;
            txtSeña.Location = new Point(916, 265);
            txtSeña.Margin = new Padding(3, 4, 3, 4);
            txtSeña.Name = "txtSeña";
            txtSeña.Size = new Size(210, 27);
            txtSeña.TabIndex = 190;
            txtSeña.TextChanged += txtSeña_TextChanged_1;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label13.Location = new Point(652, 266);
            label13.Name = "label13";
            label13.Size = new Size(51, 23);
            label13.TabIndex = 189;
            label13.Text = "Seña:";
            // 
            // lblRecargo
            // 
            lblRecargo.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblRecargo.Location = new Point(963, 484);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(168, 23);
            lblRecargo.TabIndex = 188;
            lblRecargo.Text = "0%";
            lblRecargo.TextAlign = ContentAlignment.TopRight;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label8.Location = new Point(652, 484);
            label8.Name = "label8";
            label8.Size = new Size(77, 23);
            label8.TabIndex = 187;
            label8.Text = "Recargo:";
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblTotal.Location = new Point(963, 604);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(163, 23);
            lblTotal.TabIndex = 186;
            lblTotal.Text = "$0";
            lblTotal.TextAlign = ContentAlignment.TopRight;
            // 
            // lblSubtotal
            // 
            lblSubtotal.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblSubtotal.Location = new Point(963, 357);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(163, 23);
            lblSubtotal.TabIndex = 185;
            lblSubtotal.Text = "$0";
            lblSubtotal.TextAlign = ContentAlignment.TopRight;
            // 
            // lblDescuento
            // 
            lblDescuento.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblDescuento.Location = new Point(963, 544);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(168, 23);
            lblDescuento.TabIndex = 184;
            lblDescuento.Text = "0%";
            lblDescuento.TextAlign = ContentAlignment.TopRight;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label5.Location = new Point(651, 544);
            label5.Name = "label5";
            label5.Size = new Size(95, 23);
            label5.TabIndex = 183;
            label5.Text = "Descuento:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label4.Location = new Point(652, 207);
            label4.Name = "label4";
            label4.Size = new Size(143, 23);
            label4.TabIndex = 182;
            label4.Text = "Método de pago:";
            // 
            // cmbDto
            // 
            cmbDto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDto.FormattingEnabled = true;
            cmbDto.Location = new Point(916, 147);
            cmbDto.Name = "cmbDto";
            cmbDto.Size = new Size(210, 28);
            cmbDto.TabIndex = 175;
            cmbDto.SelectedIndexChanged += cmbDto_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label3.Location = new Point(651, 604);
            label3.Name = "label3";
            label3.Size = new Size(50, 23);
            label3.TabIndex = 181;
            label3.Text = "Total:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label2.Location = new Point(651, 357);
            label2.Name = "label2";
            label2.Size = new Size(78, 23);
            label2.TabIndex = 180;
            label2.Text = "Subtotal:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label10.Location = new Point(652, 148);
            label10.Name = "label10";
            label10.Size = new Size(150, 23);
            label10.TabIndex = 179;
            label10.Text = "Aplicar descuento:";
            // 
            // cmbMetodos
            // 
            cmbMetodos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodos.FormattingEnabled = true;
            cmbMetodos.Location = new Point(916, 206);
            cmbMetodos.Name = "cmbMetodos";
            cmbMetodos.Size = new Size(210, 28);
            cmbMetodos.TabIndex = 176;
            cmbMetodos.SelectedIndexChanged += cmbMetodos_SelectedIndexChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvCobro);
            groupBox2.Location = new Point(26, 66);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(481, 265);
            groupBox2.TabIndex = 197;
            groupBox2.TabStop = false;
            groupBox2.Text = "Se cobra:";
            // 
            // dgvCobro
            // 
            dgvCobro.AllowUserToAddRows = false;
            dgvCobro.AllowUserToDeleteRows = false;
            dgvCobro.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvCobro.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCobro.GridColor = SystemColors.InactiveCaption;
            dgvCobro.Location = new Point(21, 43);
            dgvCobro.Margin = new Padding(3, 4, 3, 4);
            dgvCobro.Name = "dgvCobro";
            dgvCobro.ReadOnly = true;
            dgvCobro.RowHeadersWidth = 51;
            dgvCobro.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvCobro.Size = new Size(437, 204);
            dgvCobro.TabIndex = 205;
            dgvCobro.SelectionChanged += dgvCobro_SelectionChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblSinCombo);
            groupBox3.Controls.Add(btbConsumir);
            groupBox3.Controls.Add(lblNoEs);
            groupBox3.Controls.Add(dgvCombo);
            groupBox3.Location = new Point(26, 357);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(481, 384);
            groupBox3.TabIndex = 200;
            groupBox3.TabStop = false;
            groupBox3.Text = "Consumir combo";
            // 
            // btbConsumir
            // 
            btbConsumir.BackColor = SystemColors.GradientInactiveCaption;
            btbConsumir.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btbConsumir.Location = new Point(344, 277);
            btbConsumir.Margin = new Padding(3, 4, 3, 4);
            btbConsumir.Name = "btbConsumir";
            btbConsumir.Size = new Size(114, 42);
            btbConsumir.TabIndex = 205;
            btbConsumir.Text = "Consumir";
            btbConsumir.UseVisualStyleBackColor = false;
            btbConsumir.Click += btnConsumir_Click;
            // 
            // lblNoEs
            // 
            lblNoEs.BackColor = SystemColors.ScrollBar;
            lblNoEs.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNoEs.Location = new Point(21, 141);
            lblNoEs.Name = "lblNoEs";
            lblNoEs.Size = new Size(437, 54);
            lblNoEs.TabIndex = 200;
            lblNoEs.Text = "NO ES V.I.P.";
            lblNoEs.TextAlign = ContentAlignment.MiddleCenter;
            lblNoEs.Visible = false;
            // 
            // dgvCombo
            // 
            dgvCombo.AllowUserToAddRows = false;
            dgvCombo.AllowUserToDeleteRows = false;
            dgvCombo.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvCombo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCombo.GridColor = SystemColors.InactiveCaption;
            dgvCombo.Location = new Point(21, 64);
            dgvCombo.Margin = new Padding(3, 4, 3, 4);
            dgvCombo.MultiSelect = false;
            dgvCombo.Name = "dgvCombo";
            dgvCombo.ReadOnly = true;
            dgvCombo.RowHeadersWidth = 51;
            dgvCombo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCombo.Size = new Size(437, 204);
            dgvCombo.TabIndex = 204;
            // 
            // lblSinCombo
            // 
            lblSinCombo.BackColor = SystemColors.ScrollBar;
            lblSinCombo.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSinCombo.Location = new Point(21, 141);
            lblSinCombo.Name = "lblSinCombo";
            lblSinCombo.Size = new Size(437, 54);
            lblSinCombo.TabIndex = 206;
            lblSinCombo.Text = "SIN COMBO ASOCIADO";
            lblSinCombo.TextAlign = ContentAlignment.MiddleCenter;
            lblSinCombo.Visible = false;
            // 
            // FrmTotalizar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(1179, 753);
            Controls.Add(cmbCliente);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label9);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label14);
            Controls.Add(txtSeña);
            Controls.Add(label13);
            Controls.Add(lblRecargo);
            Controls.Add(label8);
            Controls.Add(lblTotal);
            Controls.Add(lblSubtotal);
            Controls.Add(lblDescuento);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cmbDto);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label10);
            Controls.Add(cmbMetodos);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(groupBox3);
            Name = "FrmTotalizar";
            StartPosition = FormStartPosition.CenterScreen;
            Load += FrmTotalizar_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCobro).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCombo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Button btnCobrar;
        private Button btnVolver;
        private ComboBox cmbCliente;
        private Label label12;
        private Label label11;
        private Label label9;
        private Label label7;
        private Label label6;
        private Label label14;
        private TextBox txtSeña;
        private Label label13;
        private Label lblRecargo;
        private Label label8;
        private Label lblTotal;
        private Label lblSubtotal;
        private Label lblDescuento;
        private Label label5;
        private Label label4;
        private ComboBox cmbDto;
        private Label label3;
        private Label label2;
        private Label label10;
        private ComboBox cmbMetodos;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label lblNoEs;
        private DataGridView dgvCombo;
        private DataGridView dgvCobro;
        private Button btbConsumir;
        private Label lblCombo;
        private Label label16;
        private Label label15;
        private Label lblSinCombo;
    }
}