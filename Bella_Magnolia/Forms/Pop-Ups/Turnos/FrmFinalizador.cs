using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using L2_BE;
using L3_BL;

namespace L1_GUI.Forms.Pop_Ups.Turnos
{
    public partial class FrmFinalizador : Form
    {
        DataGridViewSelectedRowCollection rowsSeleccionados;
        TurnoBL blTurno;

        public FrmFinalizador(DataGridViewSelectedRowCollection pRows)
        {
            


            try
            {
                InitializeComponent();
                rowsSeleccionados = pRows;
                blTurno = new TurnoBL();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmFinalizador_Load(object sender, EventArgs e)
        {

            try
            {
                if (rowsSeleccionados.Count > 1)
                    label8.Text = $"FINALIZANDO [{rowsSeleccionados.Count}] TURNOS";
                else
                {
                    label8.Text = $"FINALIZANDO [{rowsSeleccionados.Count}] TURNO";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {

            try
            {
                string estado = "";

                foreach (Control control in gbRadioButtons.Controls)
                {
                    if (control is RadioButton rb)
                    {
                        if (rb.Checked)
                        {
                            estado = rb.Text;
                            break;
                        }
                    }
                   
                }

                if (estado == "")
                {

                    MessageBox.Show("Debe seleccionar una opción para finalizar el turno", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                List<int> turnos = new List<int>();

                foreach (DataGridViewRow row in rowsSeleccionados)
                {

                    turnos.Add(Convert.ToInt32(row.Cells["ID"].Value));
                }

                blTurno.CambiarEstadoTurno(turnos, Enum.Parse<TurnoBE.EstadosTurno>(estado));

                MessageBox.Show($"Se han {estado.ToLower()} exitosamente {turnos.Count} turno(s)", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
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
