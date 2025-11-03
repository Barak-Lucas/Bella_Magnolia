namespace L1_GUI.Forms.Principales.Metricas
{
    partial class FrmDashboard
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            btnMES = new Button();
            btnAÑO = new Button();
            groupBox1 = new GroupBox();
            button8 = new Button();
            button7 = new Button();
            button6 = new Button();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            btnSEMANA = new Button();
            btn30 = new Button();
            btnHOY = new Button();
            label1 = new Label();
            label2 = new Label();
            lblIngresos = new Label();
            lblInsumos = new Label();
            label7 = new Label();
            lblServicios = new Label();
            label9 = new Label();
            btnIMPRIMIR = new Button();
            btnVolver = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            SuspendLayout();
            // 
            // btnMES
            // 
            btnMES.BackColor = SystemColors.GradientInactiveCaption;
            btnMES.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnMES.Location = new Point(791, 15);
            btnMES.Margin = new Padding(3, 2, 3, 2);
            btnMES.Name = "btnMES";
            btnMES.Size = new Size(149, 42);
            btnMES.TabIndex = 8;
            btnMES.Text = "Este mes";
            btnMES.UseVisualStyleBackColor = false;
            // 
            // btnAÑO
            // 
            btnAÑO.BackColor = SystemColors.GradientInactiveCaption;
            btnAÑO.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnAÑO.Location = new Point(1197, 15);
            btnAÑO.Margin = new Padding(3, 2, 3, 2);
            btnAÑO.Name = "btnAÑO";
            btnAÑO.Size = new Size(149, 42);
            btnAÑO.TabIndex = 9;
            btnAÑO.Text = "Este año";
            btnAÑO.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button8);
            groupBox1.Controls.Add(button7);
            groupBox1.Controls.Add(button6);
            groupBox1.Controls.Add(chart1);
            groupBox1.Location = new Point(12, 269);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1334, 462);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            // 
            // button8
            // 
            button8.BackColor = SystemColors.GradientInactiveCaption;
            button8.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            button8.Location = new Point(1085, 368);
            button8.Margin = new Padding(3, 2, 3, 2);
            button8.Name = "button8";
            button8.Size = new Size(149, 42);
            button8.TabIndex = 18;
            button8.Text = "Ingresos serv.";
            button8.UseVisualStyleBackColor = false;
            // 
            // button7
            // 
            button7.BackColor = SystemColors.GradientInactiveCaption;
            button7.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            button7.Location = new Point(1085, 208);
            button7.Margin = new Padding(3, 2, 3, 2);
            button7.Name = "button7";
            button7.Size = new Size(149, 42);
            button7.TabIndex = 17;
            button7.Text = "Ingresos ventas";
            button7.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            button6.BackColor = SystemColors.GradientInactiveCaption;
            button6.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            button6.Location = new Point(1085, 63);
            button6.Margin = new Padding(3, 2, 3, 2);
            button6.Name = "button6";
            button6.Size = new Size(149, 42);
            button6.TabIndex = 16;
            button6.Text = "Todos los turnos";
            button6.UseVisualStyleBackColor = false;
            // 
            // chart1
            // 
            chart1.BackColor = Color.FromArgb(255, 204, 204);
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(50, 59);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(1195, 375);
            chart1.TabIndex = 10;
            chart1.Text = "chart1";
            // 
            // btnSEMANA
            // 
            btnSEMANA.BackColor = SystemColors.GradientInactiveCaption;
            btnSEMANA.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnSEMANA.Location = new Point(589, 15);
            btnSEMANA.Margin = new Padding(3, 2, 3, 2);
            btnSEMANA.Name = "btnSEMANA";
            btnSEMANA.Size = new Size(149, 42);
            btnSEMANA.TabIndex = 12;
            btnSEMANA.Text = "Esta semana";
            btnSEMANA.UseVisualStyleBackColor = false;
            // 
            // btn30
            // 
            btn30.BackColor = SystemColors.GradientInactiveCaption;
            btn30.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btn30.Location = new Point(990, 15);
            btn30.Margin = new Padding(3, 2, 3, 2);
            btn30.Name = "btn30";
            btn30.Size = new Size(149, 42);
            btn30.TabIndex = 13;
            btn30.Text = "Ultimos 30 días";
            btn30.UseVisualStyleBackColor = false;
            // 
            // btnHOY
            // 
            btnHOY.BackColor = SystemColors.GradientInactiveCaption;
            btnHOY.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnHOY.Location = new Point(387, 15);
            btnHOY.Margin = new Padding(3, 2, 3, 2);
            btnHOY.Name = "btnHOY";
            btnHOY.Size = new Size(149, 42);
            btnHOY.TabIndex = 14;
            btnHOY.Text = "Día de hoy";
            btnHOY.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.GrayText;
            label1.Location = new Point(18, 23);
            label1.Name = "label1";
            label1.Size = new Size(336, 25);
            label1.TabIndex = 15;
            label1.Text = "FILTRAR MÉTRICAS DESDE:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.GrayText;
            label2.Location = new Point(30, 129);
            label2.Name = "label2";
            label2.Size = new Size(242, 25);
            label2.TabIndex = 16;
            label2.Text = "INGRESOS BRUTOS:";
            // 
            // lblIngresos
            // 
            lblIngresos.AutoSize = true;
            lblIngresos.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIngresos.ForeColor = SystemColors.GrayText;
            lblIngresos.Location = new Point(293, 129);
            lblIngresos.Name = "lblIngresos";
            lblIngresos.Size = new Size(36, 25);
            lblIngresos.TabIndex = 19;
            lblIngresos.Text = "$0";
            // 
            // lblInsumos
            // 
            lblInsumos.AutoSize = true;
            lblInsumos.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInsumos.ForeColor = SystemColors.GrayText;
            lblInsumos.Location = new Point(714, 213);
            lblInsumos.Name = "lblInsumos";
            lblInsumos.Size = new Size(24, 25);
            lblInsumos.TabIndex = 23;
            lblInsumos.Text = "0";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.GrayText;
            label7.Location = new Point(30, 213);
            label7.Name = "label7";
            label7.Size = new Size(257, 25);
            label7.TabIndex = 22;
            label7.Text = "SERVICIOS TOTALES:";
            // 
            // lblServicios
            // 
            lblServicios.AutoSize = true;
            lblServicios.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblServicios.ForeColor = SystemColors.GrayText;
            lblServicios.Location = new Point(303, 213);
            lblServicios.Name = "lblServicios";
            lblServicios.Size = new Size(24, 25);
            lblServicios.TabIndex = 21;
            lblServicios.Text = "0";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.GrayText;
            label9.Location = new Point(450, 213);
            label9.Name = "label9";
            label9.Size = new Size(258, 25);
            label9.TabIndex = 20;
            label9.Text = "INSUMOS VENDIDOS:";
            // 
            // btnIMPRIMIR
            // 
            btnIMPRIMIR.BackColor = Color.LightSteelBlue;
            btnIMPRIMIR.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnIMPRIMIR.Location = new Point(1197, 213);
            btnIMPRIMIR.Margin = new Padding(3, 2, 3, 2);
            btnIMPRIMIR.Name = "btnIMPRIMIR";
            btnIMPRIMIR.Size = new Size(149, 42);
            btnIMPRIMIR.TabIndex = 24;
            btnIMPRIMIR.Text = "IMPRIMIR";
            btnIMPRIMIR.UseVisualStyleBackColor = false;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(1197, 129);
            btnVolver.Margin = new Padding(3, 2, 3, 2);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(149, 42);
            btnVolver.TabIndex = 25;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // FrmDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(1382, 753);
            Controls.Add(btnVolver);
            Controls.Add(btnIMPRIMIR);
            Controls.Add(lblInsumos);
            Controls.Add(label7);
            Controls.Add(lblServicios);
            Controls.Add(label9);
            Controls.Add(lblIngresos);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnHOY);
            Controls.Add(btn30);
            Controls.Add(btnAÑO);
            Controls.Add(btnMES);
            Controls.Add(btnSEMANA);
            Controls.Add(groupBox1);
            Name = "FrmDashboard";
            Text = "Dashboard";
            FormClosed += FrmDashboard_FormClosed;
            Load += FrmDashboard_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnMES;
        private Button btnAÑO;
        private GroupBox groupBox1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private Button btnSEMANA;
        private Button btn30;
        private Button btnHOY;
        private Label label1;
        private Button button8;
        private Button button7;
        private Button button6;
        private Label label2;
        private Label lblIngresos;
        private Label lblInsumos;
        private Label label7;
        private Label lblServicios;
        private Label label9;
        private Button btnIMPRIMIR;
        private Button btnVolver;
    }
}