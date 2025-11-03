using L2_BE;
using L3_BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L1_GUI.Forms.Pop_Ups.Modificadores
{
    public partial class FrmModifUsuario : Form
    {
        UsuarioBE usuarioModif;
        UsuarioBL blUsuario;


        public FrmModifUsuario(UsuarioBE pUsuario)
        {
            InitializeComponent();
            this.usuarioModif = pUsuario;
            this.blUsuario = new UsuarioBL();
        }

        private void FrmModifUsuario_Load(object sender, EventArgs e)
        {

            try
            {
                txtNombreUsuario.Text = usuarioModif.Nombre;
                txtContraseña1.Text = blUsuario.GetContraseña(usuarioModif.ID);
                txtContraseña2.Text = txtContraseña1.Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNombreUsuario.Text.Length < 4)
                {
                    MessageBox.Show("Longitud del nombre de usuario debe ser al menos 4 caracteres", "Campos obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (txtContraseña1.Text.Length < 4)
                {
                    MessageBox.Show("Ingrese al menos 4 caracteres como contraseña", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (txtContraseña1.Text != txtContraseña2.Text)
                {
                    MessageBox.Show("Las contraseñas no coinciden", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                string nombreUsuario = txtNombreUsuario.Text;
                string contraseña = txtContraseña1.Text;


                usuarioModif.Nombre = txtNombreUsuario.Text;
                usuarioModif.Contraseña = txtContraseña1.Text;

                blUsuario.Modificar(usuarioModif);

                MessageBox.Show("¡Usuario modificado!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("El email ingresado no es válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error capturado, verifique que los campos ingresados sean válidos. Mensaje de error: {Environment.NewLine} {ex.Message}", "Error al dar de alta al Usuario", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void toggle1_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                if (toggle1.Checked)
                {
                    txtContraseña1.UseSystemPasswordChar = false;
                }
                else
                {
                    txtContraseña1.UseSystemPasswordChar = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void toggle2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (toggle2.Checked)
                {
                    txtContraseña2.UseSystemPasswordChar = false;
                }
                else
                {
                    txtContraseña2.UseSystemPasswordChar = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
