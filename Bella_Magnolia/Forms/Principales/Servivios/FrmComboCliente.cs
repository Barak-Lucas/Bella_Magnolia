using L1_GUI.Forms.Pop_Ups;
using L2_BE;
using L3_BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L1_GUI.Forms.Principales.Servivios
{
    public partial class FrmComboCliente : Form
    {
        Form frmPadre;
        List<ClienteBE> listaClientes;
        ClienteBL blCliente;
        ComboBL blCombo;
        public FrmComboCliente(Form pFrmPadre)
        {
            


            try
            {
                InitializeComponent();
                this.blCombo = new ComboBL();
                this.frmPadre = pFrmPadre;
                this.blCliente = new ClienteBL();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FrmComboCliente_Load(object sender, EventArgs e)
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

        private void txtBuscarPorNombre_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                string patron = txtBuscarPorNombre.Text.Trim();
                Regex reNombre = new Regex(patron, RegexOptions.IgnoreCase);

                dgvClientes.DataSource = null;
                dgvClientes.DataSource = (from c in listaClientes where (reNombre.IsMatch(c.ToString()) || reNombre.IsMatch(c.Numero)) && c.Activo && c.VIP select c).ToList();
                dgvClientes.Refresh();
                ConfigurarVistaDGV();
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
                listaClientes = blCliente.ConsultarClientes();
                this.dgvClientes.DataSource = null;
                this.dgvClientes.DataSource = listaClientes.Where(c => c.Activo == true && c.VIP).ToList();
                this.dgvClientes.Refresh();
                this.dgvClientes.ClearSelection();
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

        private void FrmComboCliente_FormClosed(object sender, FormClosedEventArgs e)
        {

            try
            {
                this.frmPadre.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                if (dgvClientes.SelectedRows.Count > 0)
                {
                    int id = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["ID"].Value);
                    ComboBE comboSeleccionado = blCombo.BuscarComboCliente(id);

                    if (comboSeleccionado != null)
                    {
                        lbEstadoCombo.Items.Clear();

                        txtNumero.Text = comboSeleccionado.Numero;
                        txtNombre.Text = comboSeleccionado.Nombre;

                        foreach (ServicioBE servicio in comboSeleccionado.Servicios)
                        {
                            string consumido = servicio.Consumido ? "CONSUMIDO" : "DISPONIBLE";
                            lbEstadoCombo.Items.Add($"{servicio} - [{consumido}]\r");
                        }
                    }
                    else
                    {

                        lbEstadoCombo.Items.Clear();

                        txtNumero.Text = "SIN COMBO";
                        txtNombre.Text = "SIN COMBO ";
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOtorgar_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvClientes.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar un cliente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["ID"].Value);
                ClienteBE clienteSeleccioando = listaClientes.Find(x => x.ID == id);

                FrmBuscarCombo frmBuscarCombo = new FrmBuscarCombo(clienteSeleccioando);
                frmBuscarCombo.ShowDialog();

                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvClientes.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar un cliente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["ID"].Value);
                ClienteBE clienteSeleccioando = listaClientes.Find(x => x.ID == id);


                DialogResult result = MessageBox.Show($"¿Está completamente segura de que quiere desvincular el combo [{txtNombre.Text}] " +
                                                      $"del cliente [{clienteSeleccioando}]?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result != DialogResult.OK)
                {
                    MessageBox.Show("Operación cancelada", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                blCombo.DesvincularComboCliente(clienteSeleccioando);


                MessageBox.Show("¡Combo desvinculado!", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
