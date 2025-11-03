using L1_GUI.Forms.Pop_Ups.Modificadores;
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

namespace L1_GUI.Forms.Principales.Usuarios
{
    public partial class FrmUsuarios : Form
    {
        RolBL blRol;
        UsuarioBL blUsuario;
        UsuarioBE usuarioLogeado;
        Form frmPrincipal;

        public FrmUsuarios(Form pFrmPrincipal, UsuarioBE pUsuarioLoggeado)
        {
           


            try
            {
                InitializeComponent();
                this.blRol = new RolBL();
                this.blUsuario = new UsuarioBL();
                this.frmPrincipal = pFrmPrincipal;
                this.usuarioLogeado = pUsuarioLoggeado;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            try
            {
                ConfigurarComponentes();
                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDarDeAlta_Click(object sender, EventArgs e)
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
                if (cmbRol.Items.Count == 0)
                {
                    DialogResult result = MessageBox.Show("Dará de alta a un Usuario sin un rol inicial. Recuerde que puede asignarle un rol más tarde \r " +
                                                          "¿Continuar?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if (result == DialogResult.Cancel) return;
                }
                if (blUsuario.ConsultarUsuarios().Find(u => u.Nombre.ToLower() == txtNombreUsuario.Text.ToLower()) != null)
                {
                    MessageBox.Show("El nombre de usuario ya se encuentra en uso", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                #region captura de datos

                string nombreUsuario = txtNombreUsuario.Text;
                string contraseña = txtContraseña1.Text;

                PermisoCompuestoBE rolInicial = (PermisoCompuestoBE)cmbRol.SelectedValue;
                #endregion

                UsuarioBE usuario = new UsuarioBE(nombreUsuario, contraseña, rolInicial);
                blUsuario.Alta(usuario);
                RefrescarDGV();
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Error capturado, verifique que los campos ingresados sean válidos. Mensaje de error: {Environment.NewLine} {ex.Message}", "Error al dar de alta al Usuario", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarComponentes()
        {

            try
            {
                txtContraseña1.MaxLength = 20;
                txtContraseña2.MaxLength = 20;
                txtNombreUsuario.MaxLength = 20;
                cmbRol.DataSource = blRol.ConsultarRoles();
                dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvUsuarios.MultiSelect = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void RefrescarDGV()
        {
            try
            {
                dgvUsuarios.DataSource = null;
                dgvUsuarios.DataSource = blUsuario.ConsultarUsuarios();

                foreach (DataGridViewRow row in dgvUsuarios.Rows)
                {
                    if (!(bool)row.Cells["Activo"].Value)
                    {
                        row.DefaultCellStyle.BackColor = Color.DarkGray;
                    }
                    else if ((bool)row.Cells["Bloqueado"].Value)
                    {
                        row.DefaultCellStyle.BackColor = Color.Salmon;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.LightBlue;
                    }
                }

                ConfigurarVistaDGV();
                dgvUsuarios.Refresh();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); ;
            }

        }

        private void ConfigurarVistaDGV()
        {
            dgvUsuarios.Columns["Contraseña"].Visible = false;
            dgvUsuarios.Columns["ID"].Visible = false;
            dgvUsuarios.Columns["Nombre"].HeaderText = "Nombre de usuario";
            dgvUsuarios.Columns["Nombre"].Width = 200;
        }

        private void btnModif_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsuarios.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Debe seleccionar un usuario", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["ID"].Value) == 1)
                {
                    MessageBox.Show("No se puede modificar al usuario ADMIN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int id = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["ID"].Value);
                FrmModifUsuario frmUsuarioModif = new FrmModifUsuario(blUsuario.BuscarUsuario(id));
                frmUsuarioModif.ShowDialog();

                RefrescarDGV();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDesbloquear_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsuarios.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Debe seleccionar un usuario", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (!Convert.ToBoolean(dgvUsuarios.SelectedRows[0].Cells["Bloqueado"].Value))
                {
                    MessageBox.Show("El usuario ya se encuentra desbloqueado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                int id = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["ID"].Value);
                blUsuario.DesbloquearUsuario(blUsuario.BuscarUsuario(id));
                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReactivar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsuarios.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Debe seleccionar un usuario", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (Convert.ToBoolean(dgvUsuarios.SelectedRows[0].Cells["Activo"].Value))
                {
                    MessageBox.Show("El usuario se encuentra activo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int id = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["ID"].Value);

                blUsuario.Reactivar(id);
                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBloquear_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsuarios.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Debe seleccionar un usuario", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (Convert.ToBoolean(dgvUsuarios.SelectedRows[0].Cells["Bloqueado"].Value))
                {
                    MessageBox.Show("El usuario ya se encuentra bloqueado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["ID"].Value) == 1)
                {
                    MessageBox.Show("No se puede bloquear al usuario ADMIN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int id = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["ID"].Value);
                blUsuario.BloquearUsuario(blUsuario.BuscarUsuario(id));
                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDarDeBaja_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsuarios.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Debe seleccionar un usuario", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["ID"].Value) == 1)
                {
                    MessageBox.Show("No se puede dar de baja al usuario ADMIN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["ID"].Value) == usuarioLogeado.ID)
                {
                    MessageBox.Show("No se puede puede eliminar al mismo usuario que está usando el sistema", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int id = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["ID"].Value);

                blUsuario.Baja(id);
                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {

            try
            {
                this.frmPrincipal.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ;
        }

        private void FrmUsuarios_FormClosed(object sender, FormClosedEventArgs e)
        {

            try
            {
                frmPrincipal.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
