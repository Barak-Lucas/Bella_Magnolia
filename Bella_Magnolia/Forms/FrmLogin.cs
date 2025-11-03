using Bella_Magnolia;
using L2_BE;
using L3_BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ServicioDeEncriptado.Encriptador;

namespace L1_GUI.Forms
{
    public partial class FrmLogin : Form
    {
        UsuarioBL blUsuario;
        UsuarioBE usuarioLogin;
        string contraseñaIngresada;

        public FrmLogin()
        {
            blUsuario = new UsuarioBL();
            InitializeComponent();
            ConfigurarComponentes();
        }

        private void ConfigurarComponentes()
        {
            txtUsuario.MaxLength = 20;
            txtContraseña.MaxLength = 20;
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        private void txtContraseña_KeyPress(object sender, KeyPressEventArgs e)
        {

            try
            {

                if (Convert.ToInt32(e.KeyChar) == 13)
                {
                    btnAceptar.PerformClick();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {

            try
            {
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toggle_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                if (toggle.Checked)
                {
                    txtContraseña.UseSystemPasswordChar = false;
                }
                else
                {
                    txtContraseña.UseSystemPasswordChar = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAceptar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtContraseña.Text))
                {
                    MessageBox.Show("Complete los campos necesarios", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return; ;
                }

                string usuario = txtUsuario.Text;
                usuarioLogin = blUsuario.BuscarUsuario(usuario);

                if (usuarioLogin == null)
                {
                    MessageBox.Show("No existe ningún usuario con el nombre de usuario proporcionado", "Usuario inexistente", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (usuarioLogin.Bloqueado)
                {
                    MessageBox.Show("El usuario se encuentra bloqueado", "Usuario bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                if (!usuarioLogin.Activo)
                {
                    MessageBox.Show("El usuario se encuentra dado de baja", "Usuario dado de baja", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                if (!blUsuario.Login(usuarioLogin, txtContraseña.Text))
                {
                    MessageBox.Show("Credenciales incorrectas", "Fallo al loguear", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.Hide();

                FrmBienvenida formPrincipal = new FrmBienvenida(usuarioLogin, this);
                formPrincipal.ShowDialog();

                if (this.Visible)
                {
                    this.txtContraseña.Text = string.Empty;
                    this.txtUsuario.Text = string.Empty;
                    this.Visible = true;
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show($"{ex.Message}", "Fallo al loguear", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
