using L1_GUI.Forms.Principales;
using L1_GUI.Forms.Principales.ClienteVIP;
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

namespace L1_GUI.Forms.Pop_Ups
{
    public partial class FrmBuscarCliente : Form
    {
        List<ClienteBE> listaClientes;
        ClienteBL blCliente;
        Form frmPadre;

        public ClienteBE clienteSeleccionado { get; private set; }

        public FrmBuscarCliente(Form pFrmPadre)
        {


            try
            {
                this.frmPadre = pFrmPadre;
                InitializeComponent();
                this.blCliente = new ClienteBL();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmBuscarCliente_Load(object sender, EventArgs e)
        {

            try
            {
                dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvClientes.MultiSelect = false;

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
                //Más que nada para que no aparezcan los que ya son VIP en el buscador de clientes a la hora de crear un cliente VIP nuevo.
                if (this.frmPadre is FrmMembresia)
                    this.listaClientes = blCliente.ConsultarClientes().Where(c => c.Activo).OrderBy(c => c.VIP).ToList();
                else
                    this.listaClientes = blCliente.ConsultarClientes().Where(c => c.Activo).ToList();


                this.dgvClientes.DataSource = null;
                this.dgvClientes.DataSource = listaClientes.Where(c => c.Activo == true).ToList();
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

            try
            {
                this.dgvClientes.Columns["Numero"].Width = 150;
                this.dgvClientes.Columns["WhatsApp"].Width = 150;
                this.dgvClientes.Columns["ID"].Visible = false;
                this.dgvClientes.Columns["Activo"].Visible = false;
                this.dgvClientes.Columns["Asistencia"].Visible = false;
                this.dgvClientes.Columns["Servicios"].Visible = false;
                this.dgvClientes.Columns["VIP"].Visible = false;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void txtBuscarPorNombre_TextChanged(object sender, EventArgs e)
        {

            try
            {
                string patron = txtBuscarPorNombre.Text.Trim();
                Regex reNombre = new Regex(patron, RegexOptions.IgnoreCase);

                dgvClientes.DataSource = null;
                dgvClientes.DataSource = (from c in listaClientes where reNombre.IsMatch(c.ToString()) && c.Activo select c).ToList();
                dgvClientes.Refresh();
                ConfigurarVistaDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvClientes.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Debe seleccionar un cliente de la grilla", "Ateción", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int idCliente = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["ID"].Value);
                this.clienteSeleccionado = blCliente.BuscarCliente(idCliente);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvClientes.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Debe seleccionar un cliente de la grilla", "Ateción", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int idCliente = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["ID"].Value);
                this.clienteSeleccionado = blCliente.BuscarCliente(idCliente);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevoCliente_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();

                FrmGestionarClientes frmGestionar = new FrmGestionarClientes(this);
                frmGestionar.ShowDialog();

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
    }
}
