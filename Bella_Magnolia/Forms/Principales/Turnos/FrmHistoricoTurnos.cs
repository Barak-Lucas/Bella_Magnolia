using L2_BE;
using L3_BL;
using EstadosTurno = L2_BE.TurnoBE.EstadosTurno;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L1_GUI.Forms.Principales.Turnos
{
    public partial class FrmHistoricoTurnos : Form
    {
        TurnoBL blTurno;
        Form frmPadre;
        public FrmHistoricoTurnos(Form pFrmPadre)
        {
            


            try
            {
                InitializeComponent();
                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;

                this.dgvTurnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                this.frmPadre = pFrmPadre;
                this.blTurno = new TurnoBL();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscarPorServicio_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string patron = txtBuscarPorServicio.Text.Trim();
                Regex reNombre = new Regex(patron, RegexOptions.IgnoreCase);

                RefrescarDGV((from t in blTurno.ConsultarTurnos()
                              where (reNombre.IsMatch(t.Servicio.ToString()) || reNombre.IsMatch(t.Servicio.Numero))
                              select t).ToList());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmHistoricoTurnos_Load(object sender, EventArgs e)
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

        private void txtBuscarPorNombre_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string patron = txtBuscarPorNombre.Text.Trim();
                Regex reNombre = new Regex(patron, RegexOptions.IgnoreCase);

                RefrescarDGV((from t in blTurno.ConsultarTurnos()
                              where (reNombre.IsMatch(t.Cliente.ToString()) || reNombre.IsMatch(t.Cliente.Numero))
                              select t).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarDGV(List<TurnoBE> pLista = null)
        {

            try
            {
                this.dgvTurnos.DataSource = null;

                if (pLista != null)
                {
                    this.dgvTurnos.DataSource = pLista.Where(t => t.Estado != EstadosTurno.Pendiente && t.Estado != EstadosTurno.Realizado).ToList();
                }
                else
                {
                    this.dgvTurnos.DataSource = blTurno.ConsultarTurnos().Where(t => t.Estado != EstadosTurno.Pendiente && t.Estado != EstadosTurno.Realizado).ToList();
                }

                this.dgvTurnos.Refresh();

                foreach (DataGridViewRow row in dgvTurnos.Rows)
                {
                    if (row.Cells["Estado"].Value.ToString() == "Cobrado")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                    else if (row.Cells["Estado"].Value.ToString() == "Cancelado")
                    {
                        row.DefaultCellStyle.BackColor = Color.Gray;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.Salmon;
                    }
                }

                ConfigurarVistaDGV();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarVistaDGV()
        {
            this.dgvTurnos.Columns["ID"].Visible = false;
            this.dgvTurnos.Columns["NumeroTurno"].HeaderText = "N° de turno";
            this.dgvTurnos.Columns["Fecha"].DefaultCellStyle.Format = "dd 'de' MMM";
            this.dgvTurnos.Columns["Hora"].DefaultCellStyle.Format = "HH:mm'hs'";
        }

        private void FrmHistoricoTurnos_FormClosed(object sender, FormClosedEventArgs e)
        {

            try
            {
                frmPadre.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbCobrado_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                RefrescarDGV(blTurno.ConsultarTurnos().Where(t => t.Estado == EstadosTurno.Cobrado).ToList());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbCancelado_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                RefrescarDGV(blTurno.ConsultarTurnos().Where(t => t.Estado == EstadosTurno.Cancelado).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbAusente_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                RefrescarDGV(blTurno.ConsultarTurnos().Where(t => t.Estado == EstadosTurno.Ausente).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbTodos_CheckedChanged(object sender, EventArgs e)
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

        private void rbFecha_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                RefrescarDGV(blTurno.ConsultarTurnos().OrderBy(t => t.Fecha).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbFechasDESC_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                RefrescarDGV(blTurno.ConsultarTurnos().OrderByDescending(t => t.Fecha).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbServicio_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                RefrescarDGV(blTurno.ConsultarTurnos().OrderByDescending(t => t.Servicio.Nombre).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarSeleccion_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvTurnos.SelectedRows.Count < 1)
                {
                    MessageBox.Show("No hay turnos seleccionados para borrar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                List<int> turnosBorrar = new List<int>();

                foreach (DataGridViewRow row in dgvTurnos.SelectedRows)
                {
                    turnosBorrar.Add(Convert.ToInt32(row.Cells["ID"].Value));
                }

                blTurno.Baja(turnosBorrar);
                RefrescarDGV();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarHistorial_Click(object sender, EventArgs e)
        {

            try
            {
                try
                {

                    DialogResult result = MessageBox.Show("¿Está completamente segura de que quiere eliminar todos los turnos registrados?\r" +
                                                          "Este cambio solo podrá ser revertido si tiene un Backup creado anterior a la eliminación", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    blTurno.LimpiarHistorial();
                    RefrescarDGV();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
