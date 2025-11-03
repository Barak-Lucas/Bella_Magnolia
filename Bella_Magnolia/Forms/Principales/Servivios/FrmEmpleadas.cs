using L1_GUI.Forms.Pop_Ups;
using L1_GUI.Forms.Pop_Ups.Modificadores;
using L2_BE;
using L3_BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L1_GUI.Forms.Principales.Servivios
{
    public partial class FrmEmpleadas : Form
    {
        EmpleadaBL blEmpleada;
        List<EmpleadaBE> listaEmpleadas;

        Form formPadre;
        public FrmEmpleadas(Form pFrmPadre)
        {
           


            try
            {
                InitializeComponent();
                this.blEmpleada = new EmpleadaBL();
                this.formPadre = pFrmPadre;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void FrmEmpleadas_Load(object sender, EventArgs e)
        {

            try
            {
                RefrescarDGV();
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
                listaEmpleadas = blEmpleada.ConsultarEmpleadas();
                this.dgvEmpleadas.DataSource = null;
                this.dgvEmpleadas.DataSource = listaEmpleadas;

                ConfigurarVistaDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarVistaDGV()
        {

            try
            {
                this.dgvEmpleadas.Columns["ID"].Visible = false;
                this.dgvEmpleadas.Columns["Nacimiento"].DefaultCellStyle.Format = "dd/MM/yyyy";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtDia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 57 && e.KeyChar >= 48) || (e.KeyChar == (char)Keys.Back))
            {
                if (txtDia.Text.Length == 1 && e.KeyChar != (char)Keys.Back)
                {
                    txtMes.Focus();
                }
            }
            else
            {
                e.KeyChar = (char)Keys.None;
            }

        }

        private void txtMes_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 57 && e.KeyChar >= 48) || (e.KeyChar == (char)Keys.Back))
            {
                if (txtMes.Text.Length == 1 && e.KeyChar != (char)Keys.Back)
                {
                    txtAño.Focus();
                }
            }
            else
            {
                e.KeyChar = (char)Keys.None;
            }
        }

        private void txtAño_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(e.KeyChar <= 57 && e.KeyChar >= 48) && !(e.KeyChar == (char)Keys.Back))
            {
                e.KeyChar = (char)Keys.None;
            }

        }
        private void txtDNI_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(e.KeyChar <= 57 && e.KeyChar >= 48) && !(e.KeyChar == (char)Keys.Back))
            {
                e.KeyChar = (char)Keys.None;
            }
        }

        private void FrmEmpleadas_FormClosed(object sender, FormClosedEventArgs e)
        {

            try
            {
                this.formPadre.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {

            try
            {
                string nombre = string.IsNullOrEmpty(txtNombre.Text) ? "N/A" : txtNombre.Text;
                string apellido = string.IsNullOrEmpty(txtNombre.Text) ? "N/A" : txtApellido.Text;
                string telefono = string.IsNullOrEmpty(txtWhatsApp.Text) ? "N/A" : txtWhatsApp.Text;
                string fechaImput = $"{txtDia.Text}/{txtMes.Text}/{txtAño.Text}";

                bool dniParse = Int32.TryParse(txtDNI.Text, out int dniParseado);
                bool fechaParse = DateOnly.TryParse(fechaImput, new CultureInfo("es-AR"), out DateOnly fechaConvertida);

                //Confirmar que no desea ingresar fecha de nacimiento. 
                if (!fechaParse)
                {

                    DialogResult result = MessageBox.Show("La fecha de nacimiento ingresada no es válida.\r" +
                                                          "¿Desea continuar sin fecha de nacimiento? (Puede modificarla más tarde)", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if (result != DialogResult.OK) return;
                    else fechaConvertida = new DateOnly(01, 01, 01);

                }
                //Solicitar DNI
                if (!dniParse)
                {
                    MessageBox.Show("De ingresar el DNI de la empleada", "Información requerida", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (blEmpleada.Alta(new EmpleadaBE(nombre, apellido, dniParseado, telefono, fechaConvertida)))
                {
                    MessageBox.Show("El DNI de la empleada que intenta dar de alta ya se encuentra en el sistema con estado \"Dada de baja\"." +
                                    "\rSe ha reactivado a la empleada.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvEmpleadas.SelectedRows.Count < 1)
                    MessageBox.Show("Seleccione una empleada de la grilla", "Ateción", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                int idEmpleada = Convert.ToInt32(dgvEmpleadas.SelectedRows[0].Cells["ID"].Value);
                string nombre = dgvEmpleadas.SelectedRows[0].Cells["Nombre"].Value.ToString();
                string apellido = dgvEmpleadas.SelectedRows[0].Cells["Apellido"].Value.ToString();

                DialogResult result = MessageBox.Show($"¿Desea eliminar al cliente {nombre} {apellido}?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result != DialogResult.OK)
                {
                    MessageBox.Show("Operación cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!blEmpleada.Baja(idEmpleada))
                {
                    MessageBox.Show("Ocurrió un error durante la eliminación. No se produjo exception. Contacte con el administrador del sistema", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                RefrescarDGV();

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
                if (dgvEmpleadas.SelectedRows.Count < 1)
                    MessageBox.Show("Seleccione una empleada de la grilla", "Ateción", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                int idEmpleada = Convert.ToInt32(dgvEmpleadas.SelectedRows[0].Cells["ID"].Value);

                EmpleadaBE empleadaModif = blEmpleada.BuscarEmpleada(idEmpleada);

                FrmModifEmpleada frmModif = new FrmModifEmpleada(empleadaModif);
                frmModif.ShowDialog();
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
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void txtBuscarPorNombre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
