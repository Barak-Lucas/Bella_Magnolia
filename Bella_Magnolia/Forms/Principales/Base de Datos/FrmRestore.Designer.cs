namespace L1_GUI.Forms.Principales.Base_de_Datos
{
    partial class FrmRestore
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
            btnVolver = new Button();
            label1 = new Label();
            groupBox1 = new GroupBox();
            lbRestore = new ListBox();
            button1 = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(399, 468);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 20;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(538, 54);
            label1.TabIndex = 19;
            label1.Text = "REALIZAR RESTORE";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lbRestore);
            groupBox1.Controls.Add(button1);
            groupBox1.Location = new Point(12, 83);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(538, 357);
            groupBox1.TabIndex = 21;
            groupBox1.TabStop = false;
            // 
            // lbRestore
            // 
            lbRestore.BackColor = SystemColors.GradientInactiveCaption;
            lbRestore.FormattingEnabled = true;
            lbRestore.Location = new Point(15, 26);
            lbRestore.Name = "lbRestore";
            lbRestore.Size = new Size(506, 244);
            lbRestore.TabIndex = 22;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.GradientInactiveCaption;
            button1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            button1.Location = new Point(387, 288);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(134, 42);
            button1.TabIndex = 21;
            button1.Text = "Restore";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnRestore_Click;
            // 
            // FrmRestore
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(562, 533);
            Controls.Add(btnVolver);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "FrmRestore";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmRestore";
            FormClosed += FrmRestore_FormClosed;
            Load += FrmRestore_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnVolver;
        private Label label1;
        private GroupBox groupBox1;
        private Button button1;
        private ListBox lbRestore;
    }
}