namespace L1_GUI.Forms
{
    partial class FrmLogin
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
            txtUsuario = new TextBox();
            label1 = new Label();
            txtContraseña = new TextBox();
            label2 = new Label();
            groupBox1 = new GroupBox();
            btnAceptar = new Button();
            toggle = new CheckBox();
            btnCancelar = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = SystemColors.GradientInactiveCaption;
            txtUsuario.Location = new Point(219, 46);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(197, 30);
            txtUsuario.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(127, 48);
            label1.Name = "label1";
            label1.Size = new Size(86, 28);
            label1.TabIndex = 1;
            label1.Text = "Usuario:";
            // 
            // txtContraseña
            // 
            txtContraseña.BackColor = SystemColors.GradientInactiveCaption;
            txtContraseña.Location = new Point(219, 128);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(197, 30);
            txtContraseña.TabIndex = 2;
            txtContraseña.UseSystemPasswordChar = true;
            txtContraseña.KeyPress += txtContraseña_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(94, 130);
            label2.Name = "label2";
            label2.Size = new Size(119, 28);
            label2.TabIndex = 3;
            label2.Text = "Contraseña:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnAceptar);
            groupBox1.Controls.Add(toggle);
            groupBox1.Controls.Add(btnCancelar);
            groupBox1.Controls.Add(txtUsuario);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtContraseña);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(30, 31);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(522, 299);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Inicio de sesión";
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = SystemColors.GradientInactiveCaption;
            btnAceptar.Location = new Point(94, 224);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(134, 42);
            btnAceptar.TabIndex = 4;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click_1;
            // 
            // toggle
            // 
            toggle.AutoSize = true;
            toggle.Location = new Point(443, 130);
            toggle.Name = "toggle";
            toggle.Size = new Size(56, 27);
            toggle.TabIndex = 61;
            toggle.Text = "👁";
            toggle.UseVisualStyleBackColor = true;
            toggle.CheckedChanged += toggle_CheckedChanged;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = SystemColors.GradientInactiveCaption;
            btnCancelar.Location = new Point(282, 224);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(134, 42);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(582, 353);
            Controls.Add(groupBox1);
            DoubleBuffered = true;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inicio de sesión";
            Load += FrmLogin_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtUsuario;
        private Label label1;
        private TextBox txtContraseña;
        private Label label2;
        private GroupBox groupBox1;
        private Button btnCancelar;
        private CheckBox toggle;
        private Button btnAceptar;
    }
}