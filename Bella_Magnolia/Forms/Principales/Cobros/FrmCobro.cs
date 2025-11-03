using L1_GUI.Forms.Pop_Ups;
using L3_BL;
using L2_BE;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using L1_GUI.Forms.Pop_Ups.Cobros;

namespace L1_GUI.Forms.Principales
{
    public partial class FrmCobro : Form
    {
        Form frmPrincipal;
        TurnoBL blTurno;
        List<TurnoBE> listaTurnos;

        public FrmCobro(Form pFrmPrincipal)
        {
           

            try
            {
                InitializeComponent();
                this.frmPrincipal = pFrmPrincipal;
                this.blTurno = new TurnoBL();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmCobro_Load(object sender, EventArgs e)
        {

            try
            {
                this.dgvCobrosPendientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                this.RefrescarDGV();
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
                listaTurnos = blTurno.ConsultarTurnos().Where(turno => turno.Estado != TurnoBE.EstadosTurno.Pendiente && turno.Estado != TurnoBE.EstadosTurno.Cobrado).ToList();
                this.dgvCobrosPendientes.DataSource = null;
                this.dgvCobrosPendientes.DataSource = listaTurnos;

                foreach (DataGridViewRow row in dgvCobrosPendientes.Rows)
                {
                    string estado = row.Cells["Estado"].Value.ToString();

                    if (estado == "Realizado")
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                    else if (estado == "Ausente")
                        row.DefaultCellStyle.BackColor = Color.Salmon;
                    else if (estado == "Cancelado")
                        row.DefaultCellStyle.BackColor = Color.LightGray;
                }

                this.dgvCobrosPendientes.Refresh();
                this.label1.Text = $"COBROS PENDIENTES [{listaTurnos.Count}]";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCobrar_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvCobrosPendientes.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Debe seleccionar al menos un servicio a cobrar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                List<TurnoBE> turnos = new List<TurnoBE>();

                foreach (DataGridViewRow row in dgvCobrosPendientes.SelectedRows)
                {
                    turnos.Add(listaTurnos.Find(t => t.ID == Convert.ToInt32(row.Cells["ID"].Value)));
                }

                FrmTotalizar frmTotalizar = new FrmTotalizar(turnos);
                frmTotalizar.ShowDialog();

                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmCobro_FormClosed(object sender, FormClosedEventArgs e)
        {

            try
            {
                this.frmPrincipal.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCobrarSeña_Click(object sender, EventArgs e)
        {

            try
            {
                FrmCobrarSeña frmSeña = new FrmCobrarSeña();
                frmSeña.ShowDialog();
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
