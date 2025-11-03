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
using static L2_BE.TurnoBE;

namespace L1_GUI.Forms.Principales
{
    public partial class FrmCarteraDeClientes : Form
    {
        Form frmBienvenida;
        List<ClienteBE> listaClientes;
        List<TurnoBE> listaTurnos;
        ClienteBL blCliente;
        TurnoBL blTurno;
        public FrmCarteraDeClientes(Form pfrmBienvenida)
        {

            try
            {
                InitializeComponent();

                this.blTurno = new TurnoBL();
                this.listaTurnos = blTurno.ConsultarTurnos();
                this.blCliente = new ClienteBL();
                this.frmBienvenida = pfrmBienvenida;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void FrmCarteraDeClientes_Load(object sender, EventArgs e)
        {
            try
            {
                this.dgvCartera.MultiSelect = false;
                this.dgvCartera.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                RefrescarDGV();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmCarteraDeClientes_FormClosed(object sender, FormClosedEventArgs e)
        {

            try
            {
                if (frmBienvenida != null) frmBienvenida.Show();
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

        private void RefrescarDGV()
        {

            try
            {
                this.listaClientes = blCliente.ConsultarClientes();
                this.listaTurnos = blTurno.ConsultarTurnos();

                foreach (ClienteBE cliente in listaClientes)
                {
                    ActualizarLabelsAsistencia(cliente.ID);
                    lblTotal.Text = CantidadTurnosCliente(cliente.ID).ToString();

                    cliente.Asistencia = Decimal.TryParse(lblAsist.Text.Replace("%", ""), out decimal pAssitencia) == false ? 0 : pAssitencia;
                    cliente.Servicios = Int32.Parse(lblTotal.Text);
                }

                this.dgvCartera.DataSource = null;
                this.dgvCartera.DataSource = listaClientes.Where(c => c.Activo == true).ToList();
                this.dgvCartera.Refresh();
                ConfigurarVistaDGV();
                dgvCartera.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarVistaDGV()
        {
            this.dgvCartera.Columns["Numero"].Width = 150;
            this.dgvCartera.Columns["WhatsApp"].Width = 150;
            this.dgvCartera.Columns["ID"].Visible = false;
            this.dgvCartera.Columns["Activo"].Visible = false;
            this.dgvCartera.Columns["DNI"].Visible = false;
            this.dgvCartera.Columns["Asistencia"].DefaultCellStyle.Format = "0.##'%'";

            foreach (DataGridViewRow row in dgvCartera.Rows)
            {
                if (Convert.ToBoolean(row.Cells["VIP"].Value.ToString()))
                {
                    row.DefaultCellStyle.BackColor = Color.LightGoldenrodYellow;
                }
            }
        }

        private void dgvCartera_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                if (this.dgvCartera.SelectedRows.Count > 0)
                {
                    int idCliente = Convert.ToInt32(dgvCartera.SelectedRows[0].Cells["ID"].Value);

                    ClienteBE cliente = blCliente.BuscarCliente(idCliente);

                    DateOnly? ultimo = UltimoServicio(idCliente);
                    DateOnly? proximo = ProximoServicio(idCliente);

                    lblNombre.Text = $"{cliente.Nombre} {cliente.Apellido}";
                    ActualizarLabelsAsistencia(idCliente);
                    lblUlt.Text = ultimo == null ? "Sin registro" : $"{ultimo.Value.ToString("dd/MM/yyyy")}";
                    lblProx.Text = proximo == null ? "Sin turnos pendientes" : $"{proximo.Value.ToString("dd/MM/yyyy")}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ActualizarLabelsAsistencia(int pClienteID)
        {
            List<TurnoBE> turnosCliente = listaTurnos.Where(t => t.Cliente.ID == pClienteID && t.Estado != EstadosTurno.Pendiente).ToList();

            if (turnosCliente.Count > 0)
            {
                decimal cantidadTurnos = turnosCliente.Count;
                decimal turnosAsistidos = turnosCliente.Where(t => t.Estado == EstadosTurno.Realizado || t.Estado == EstadosTurno.Cobrado).ToList().Count;

                decimal asistencia = (turnosAsistidos / cantidadTurnos) * 100;

                lblAsist.Text = asistencia.ToString("0.##'%'");

            }
            else
            {
                lblTotal.Text = turnosCliente.Count.ToString();
                lblAsist.Text = "0%";
            }

        }

        public int CantidadTurnosCliente(int pClienteID)
        {
            return listaTurnos.Where(t => t.Cliente.ID == pClienteID).ToList().Count;
        }

        public DateOnly? UltimoServicio(int pClienteID)
        {
            try
            {

                return listaTurnos.Where(t => t.Cliente.ID == pClienteID).OrderBy(t => t.Fecha).First().Fecha;

            }
            catch (InvalidOperationException ex)
            {
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public DateOnly? ProximoServicio(int pClienteID)
        {

            try
            {
                return listaTurnos.Where(t => t.Cliente.ID == pClienteID && t.Estado == EstadosTurno.Pendiente).OrderBy(t => t.Fecha).First().Fecha;
            }
            catch (InvalidOperationException ex)
            {
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

        }

        private void rbMejorAsistencia_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                if (rbMejorAsistencia.Checked)
                {
                    if (listaClientes.Count > 0)
                    {
                        listaClientes = listaClientes.OrderByDescending(c => c.Asistencia).ToList();

                        this.dgvCartera.DataSource = listaClientes.Where(c => c.Activo == true).ToList();
                        this.dgvCartera.Refresh();
                        ConfigurarVistaDGV();
                        this.dgvCartera.Columns["Asistencia"].DisplayIndex = 0;
                        dgvCartera.ClearSelection();
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbCantidadServicios_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                if (rbCantidadServicios.Checked)
                {
                    if (listaClientes.Count > 0)
                    {
                        listaClientes = listaClientes.OrderByDescending(c => c.Servicios).ToList();

                        this.dgvCartera.DataSource = listaClientes.Where(c => c.Activo == true).ToList();
                        this.dgvCartera.Refresh();
                        ConfigurarVistaDGV();
                        this.dgvCartera.Columns["Servicios"].DisplayIndex = 0;
                        dgvCartera.ClearSelection();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgvCartera_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (this.dgvCartera.SelectedRows.Count > 0)
                {
                    int idCliente = Convert.ToInt32(dgvCartera.SelectedRows[0].Cells["ID"].Value);

                    ClienteBE cliente = blCliente.BuscarCliente(idCliente);

                    DateOnly? ultimo = UltimoServicio(idCliente);
                    DateOnly? proximo = ProximoServicio(idCliente);

                    lblNombre.Text = $"{cliente.Nombre} {cliente.Apellido}";
                    ActualizarLabelsAsistencia(idCliente);
                    lblTotal.Text = $"{CantidadTurnosCliente(idCliente)}";
                    lblUlt.Text = ultimo == null ? "Sin registro" : $"{ultimo.Value.ToString("dd/MM/yyyy")}";
                    lblProx.Text = proximo == null ? "Sin turnos pendientes" : $"{proximo.Value.ToString("dd/MM/yyyy")}";

                    this.dgvHistorial.DataSource = null;
                    this.dgvHistorial.DataSource = listaTurnos.Where(t => t.Cliente.ID == idCliente).ToList(); ;
                    this.dgvHistorial.Columns["ID"].Visible = false;
                    this.dgvHistorial.Columns["Cliente"].Visible = false;
                    this.dgvHistorial.Columns["NumeroTurno"].Visible = false;
                    this.dgvHistorial.Columns["Recordatorio"].Visible = false;
                    this.dgvHistorial.Refresh();

                }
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

                dgvCartera.DataSource = null;
                dgvCartera.DataSource = (from c in listaClientes where 
                                        reNombre.IsMatch(c.ToString()) || 
                                        reNombre.IsMatch(c.Numero) &&
                                        c.Activo select c).ToList();
                dgvCartera.Refresh();
                ConfigurarVistaDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbVIP_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbVIP.Checked)
                {
                    dgvCartera.DataSource = null;
                    dgvCartera.DataSource = (from c in listaClientes where c.VIP && c.Activo select c).ToList();
                    dgvCartera.Refresh();
                    ConfigurarVistaDGV();
                }
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
