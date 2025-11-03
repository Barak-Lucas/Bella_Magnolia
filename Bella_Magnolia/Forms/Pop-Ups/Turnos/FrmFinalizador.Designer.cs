namespace L1_GUI.Forms.Pop_Ups.Turnos
{
    partial class FrmFinalizador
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
            gbRadioButtons = new GroupBox();
            rbAusente = new RadioButton();
            rbRealizado = new RadioButton();
            rbCancelado = new RadioButton();
            label8 = new Label();
            btnVolver = new Button();
            btnFinalizar = new Button();
            gbRadioButtons.SuspendLayout();
            SuspendLayout();
            // 
            // gbRadioButtons
            // 
            gbRadioButtons.Controls.Add(rbAusente);
            gbRadioButtons.Controls.Add(rbRealizado);
            gbRadioButtons.Controls.Add(rbCancelado);
            gbRadioButtons.Location = new Point(12, 87);
            gbRadioButtons.Name = "gbRadioButtons";
            gbRadioButtons.Size = new Size(603, 95);
            gbRadioButtons.TabIndex = 45;
            gbRadioButtons.TabStop = false;
            gbRadioButtons.Text = "Finalizar por";
            // 
            // rbAusente
            // 
            rbAusente.AutoSize = true;
            rbAusente.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            rbAusente.Location = new Point(470, 45);
            rbAusente.Margin = new Padding(3, 4, 3, 4);
            rbAusente.Name = "rbAusente";
            rbAusente.Size = new Size(93, 27);
            rbAusente.TabIndex = 10;
            rbAusente.Text = "Ausente";
            rbAusente.UseVisualStyleBackColor = true;
            // 
            // rbRealizado
            // 
            rbRealizado.AutoSize = true;
            rbRealizado.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            rbRealizado.Location = new Point(35, 45);
            rbRealizado.Margin = new Padding(3, 4, 3, 4);
            rbRealizado.Name = "rbRealizado";
            rbRealizado.Size = new Size(105, 27);
            rbRealizado.TabIndex = 8;
            rbRealizado.Text = "Realizado";
            rbRealizado.UseVisualStyleBackColor = true;
            // 
            // rbCancelado
            // 
            rbCancelado.AutoSize = true;
            rbCancelado.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            rbCancelado.Location = new Point(242, 45);
            rbCancelado.Margin = new Padding(3, 4, 3, 4);
            rbCancelado.Name = "rbCancelado";
            rbCancelado.Size = new Size(111, 27);
            rbCancelado.TabIndex = 9;
            rbCancelado.Text = "Cancelado";
            rbCancelado.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 9);
            label8.Name = "label8";
            label8.Size = new Size(600, 54);
            label8.TabIndex = 46;
            label8.Text = "FINALIZANDO TURNOS";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.GradientInactiveCaption;
            btnVolver.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnVolver.Location = new Point(387, 212);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(134, 42);
            btnVolver.TabIndex = 48;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnFinalizar
            // 
            btnFinalizar.BackColor = SystemColors.GradientInactiveCaption;
            btnFinalizar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnFinalizar.Location = new Point(121, 212);
            btnFinalizar.Margin = new Padding(3, 4, 3, 4);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(134, 42);
            btnFinalizar.TabIndex = 47;
            btnFinalizar.Text = "Finalizar";
            btnFinalizar.UseVisualStyleBackColor = false;
            btnFinalizar.Click += btnFinalizar_Click;
            // 
            // FrmFinalizador
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            ClientSize = new Size(624, 277);
            Controls.Add(btnVolver);
            Controls.Add(btnFinalizar);
            Controls.Add(label8);
            Controls.Add(gbRadioButtons);
            Name = "FrmFinalizador";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Finalizar turno";
            Load += FrmFinalizador_Load;
            gbRadioButtons.ResumeLayout(false);
            gbRadioButtons.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbRadioButtons;
        private RadioButton rbRealizado;
        private RadioButton rbCancelado;
        private RadioButton rbAusente;
        private Label label8;
        private Button btnVolver;
        private Button btnFinalizar;
    }
}