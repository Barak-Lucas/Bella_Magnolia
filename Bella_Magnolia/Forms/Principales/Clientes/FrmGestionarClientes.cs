using L1_GUI.Forms.Pop_Ups;
using L2_BE;
using L3_BL;
using System.Text.RegularExpressions;
using System.Globalization;

namespace L1_GUI.Forms.Principales
{
    public partial class FrmGestionarClientes : Form
    {
        Form frmBienvenida;
        ClienteBL blCliente;
        List<ClienteBE> listClientes = new List<ClienteBE>();

        public FrmGestionarClientes(Form pFormPadre)
        {
           

            try
            {
                InitializeComponent();
                this.frmBienvenida = pFormPadre;
                this.blCliente = new ClienteBL();
                this.dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                this.dgvClientes.MultiSelect = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void FrmGestionarClientes_Load(object sender, EventArgs e)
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

        private void FrmGestionarClientes_FormClosed(object sender, FormClosedEventArgs e)
        {

            try
            {
                if (frmBienvenida != null) this.frmBienvenida.Show();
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
                    MessageBox.Show("De ingresar el DNI del cliente", "Información requerida", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (blCliente.Alta(new ClienteBE(nombre, apellido, dniParseado, telefono, fechaConvertida)))
                {
                    MessageBox.Show("El DNI del cliente que intenta dar de alta ya se encuentra en el sistema con estado \"Dado de baja\"." +
                                    "\rSe ha reactivado al cliente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (dgvClientes.SelectedRows.Count < 1)
                    MessageBox.Show("Seleccione un cliente de la grilla", "Ateción", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                int idCliente = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["ID"].Value);
                string nombre = dgvClientes.SelectedRows[0].Cells["Nombre"].Value.ToString();
                string apellido = dgvClientes.SelectedRows[0].Cells["Apellido"].Value.ToString();

                DialogResult result = MessageBox.Show($"¿Desea eliminar al cliente {nombre} {apellido}?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result != DialogResult.OK)
                {
                    MessageBox.Show("Operación cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!blCliente.Baja(idCliente))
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
                if (dgvClientes.SelectedRows.Count < 1)
                    MessageBox.Show("Seleccione un cliente de la grilla", "Ateción", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                int idCliente = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["ID"].Value);

                ClienteBE clienteModif = blCliente.BuscarCliente(idCliente);

                FrmModifCliente frmModif = new FrmModifCliente(clienteModif, () => RefrescarDGV());
                frmModif.ShowDialog();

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


        #region Eventos MISC

        private void RefrescarDGV()
        {

            try
            {
                listClientes = blCliente.ConsultarClientes();
                this.dgvClientes.DataSource = null;
                this.dgvClientes.DataSource = listClientes.Where(c => c.Activo == true).ToList();
                this.dgvClientes.Refresh();
                ConfigurarVistaDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarVistaDGV()
        {
            this.dgvClientes.Columns["WhatsApp"].Width = 150;
            this.dgvClientes.Columns["ID"].Visible = false;
            this.dgvClientes.Columns["Activo"].Visible = false;
            this.dgvClientes.Columns["Asistencia"].Visible = false;
            this.dgvClientes.Columns["Servicios"].Visible = false;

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


        private void txtBuscarPorNombre_TextChanged(object sender, EventArgs e)
        {

            try
            {
                string patron = txtBuscarPorNombre.Text.Trim();
                Regex reNombre = new Regex(patron, RegexOptions.IgnoreCase);

                dgvClientes.DataSource = null;
                dgvClientes.DataSource = (from c in listClientes where (reNombre.IsMatch(c.ToString()) || reNombre.IsMatch(c.Numero)) && c.Activo select c).ToList();
                dgvClientes.Refresh();
                ConfigurarVistaDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        #endregion


    }
}
