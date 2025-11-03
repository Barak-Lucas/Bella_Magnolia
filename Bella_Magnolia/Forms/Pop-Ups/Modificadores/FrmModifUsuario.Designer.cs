namespace L1_GUI.Forms.Pop_Ups.Modificadores
{
    partial class FrmModifUsuario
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
            toggle2 = new CheckBox();
            toggle1 = new CheckBox();
            txtContraseña2 = new TextBox();
            label4 = new Label();
            txtContraseña1 = new TextBox();
            label5 = new Label();
            txtNombreUsuario = new TextBox();
            label2 = new Label();
            btnCancelar = new Button();
            btnModificar = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(8, 9);
            label1.Name = "label1";
            label1.Size = new Size(562, 54);
            label1.TabIndex = 27;
            label1.Text = "MODIFICANDO USUARIO";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(toggle2);
            groupBox1.Controls.Add(toggle1);
            groupBox1.Controls.Add(txtContraseña2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtContraseña1);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtNombreUsuario);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnCancelar);
            groupBox1.Controls.Add(btnModificar);
            groupBox1.Location = new Point(12, 66);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(558, 376);
            groupBox1.TabIndex = 28;
            groupBox1.TabStop = false;
            // 
            // toggle2
            // 
            toggle2.AutoSize = true;
            toggle2.Location = new Point(475, 183);
            toggle2.Name = "toggle2";
            toggle2.Size = new Size(52, 24);
            toggle2.TabIndex = 59;
            toggle2.Text = "👁";
            toggle2.UseVisualStyleBackColor = true;
            toggle2.CheckedChanged += toggle2_CheckedChanged;
            // 
            // toggle1
            // 
            toggle1.AutoSize = true;
            toggle1.Location = new Point(475, 121);
            toggle1.Name = "toggle1";
            toggle1.Size = new Size(52, 24);
            toggle1.TabIndex = 58;
            toggle1.Text = "👁";
            toggle1.UseVisualStyleBackColor = true;
            toggle1.CheckedChanged += toggle1_CheckedChanged;
            // 
            // txtContraseña2
            // 
            txtContraseña2.BackColor = SystemColors.GradientInactiveCaption;
            txtContraseña2.Location = new Point(206, 183);
            txtContraseña2.Margin = new Padding(3, 2, 3, 2);
            txtContraseña2.Name = "txtContraseña2";
            txtContraseña2.Size = new Size(251, 27);
            txtContraseña2.TabIndex = 54;
            txtContraseña2.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(6, 55);
            label4.Name = "label4";
            label4.Size = new Size(194, 28);
            label4.TabIndex = 57;
            label4.Text = "Nombre de usuario:";
            // 
            // txtContraseña1
            // 
            txtContraseña1.BackColor = SystemColors.GradientInactiveCaption;
            txtContraseña1.Location = new Point(206, 118);
            txtContraseña1.Margin = new Padding(3, 2, 3, 2);
            txtContraseña1.MaxLength = 20;
            txtContraseña1.Name = "txtContraseña1";
            txtContraseña1.Size = new Size(251, 27);
            txtContraseña1.TabIndex = 53;
            txtContraseña1.UseSystemPasswordChar = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(6, 185);
            label5.Name = "label5";
            label5.Size = new Size(186, 28);
            label5.TabIndex = 56;
            label5.Text = "Repetir contraseña:";
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.BackColor = SystemColors.GradientInactiveCaption;
            txtNombreUsuario.Location = new Point(206, 57);
            txtNombreUsuario.Margin = new Padding(3, 2, 3, 2);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(251, 27);
            txtNombreUsuario.TabIndex = 52;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 118);
            label2.Name = "label2";
            label2.Size = new Size(119, 28);
            label2.TabIndex = 55;
            label2.Text = "Contraseña:";
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = SystemColors.GradientInactiveCaption;
            btnCancelar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCancelar.Location = new Point(323, 277);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(134, 42);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = SystemColors.GradientInactiveCaption;
            btnModificar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnModificar.Location = new Point(66, 277);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(134, 42);
            btnModificar.TabIndex = 7;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // FrmModifUsuario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(582, 477);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "FrmModifUsuario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Modificación de usuario";
            Load += FrmModifUsuario_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Button btnCancelar;
        private Button btnModificar;
        private TextBox txtContraseña2;
        private Label label4;
        private TextBox txtContraseña1;
        private Label label5;
        private TextBox txtNombreUsuario;
        private Label label2;
        private CheckBox toggle2;
        private CheckBox toggle1;
    }
}