using Azure.Core;
using L2_BE;
using L3_BL;
using RestSharp;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WhatsAppApi;
using EstadosTurno = L2_BE.TurnoBE.EstadosTurno;
using EstadosRecordatorio = L2_BE.TurnoBE.EstadosRecordatorio;
using System.Runtime.Intrinsics.X86;


namespace L1_GUI.Forms.Principales.Turnos
{
    public partial class FrmRecordatorios : Form
    {
        List<TurnoBE> turnosPendientes;
        TurnoBL blTurno;


        public FrmRecordatorios()
        {
           


            try
            {
                InitializeComponent();
                this.blTurno = new TurnoBL();
                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmRecordatorios_Load(object sender, EventArgs e)
        {

            try
            {
                this.dgvRecordatorios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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
                turnosPendientes = blTurno.ConsultarTurnosPendientes();
                this.dgvRecordatorios.DataSource = null;
                this.dgvRecordatorios.DataSource = turnosPendientes;
                this.dgvRecordatorios.Refresh();

                foreach (DataGridViewRow row in dgvRecordatorios.Rows)
                {
                    if (row.Cells["Recordatorio"].Value.ToString() == "Enviado")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.SkyBlue;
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

            try
            {
                this.dgvRecordatorios.Columns["ID"].Visible = false;

                this.dgvRecordatorios.Columns["Fecha"].DefaultCellStyle.Format = "dd 'de' MMM";
                this.dgvRecordatorios.Columns["Hora"].DefaultCellStyle.Format = "HH:mm'hs'";
                this.dgvRecordatorios.Columns["NumeroTurno"].Visible = false;
                this.dgvRecordatorios.Columns["Estado"].Visible = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private async Task EnviarMensajesWhatsApp(List<TurnoBE> turnosEnviar)
        {

            try
            {
                List<int> turnosModificados = new List<int>();

                foreach (TurnoBE turnoPendiente in turnosEnviar)
                {
                    string telefonoLimpio = turnoPendiente.Cliente.WhatsApp.Replace(" ", "").Replace("+", "").Replace("-", "").Replace("(", "").Replace(")","");
                    string texto = Uri.EscapeDataString($"¡Buen día {turnoPendiente.Cliente.Nombre}!. Le recordamos que el día *{turnoPendiente.Fecha.ToString("dd 'de' MMMM")}* tiene un turno de " +
                                                        $"*{turnoPendiente.Servicio.Nombre}* a las *{turnoPendiente.Hora.ToString("HH:mm'hs'")}*.");

                    // Abrir WhatsApp con chat + mensaje cargado
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = $"whatsapp://send?phone={telefonoLimpio}&text={texto}",
                        UseShellExecute = true
                    });

                    turnosModificados.Add(turnoPendiente.ID);

                    // Espera para que abras el siguiente mensaje cuando vos decidas
                    DialogResult r = MessageBox.Show("Presiona ENTER en WhatsApp cuando envíes el mensaje.\n\n¿Continuar al siguiente?", "Mensaje listo para enviar", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                    if (r != DialogResult.OK)
                        break;
                }

                if (turnosModificados.Count == turnosEnviar.Count)
                {
                    MessageBox.Show("¡Todos los recordatorios fueron enviados!", "Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Se han actualizado {turnosModificados.Count} de {turnosEnviar.Count} recordatorios pendientes.", "Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                if (turnosModificados.Count > 0) blTurno.ModificarEstadosRecordatorios(turnosModificados, EstadosRecordatorio.Enviado);
                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private async void Re_EnviarTodos_Click(object sender, EventArgs e)
        {
            if (dgvRecordatorios.Rows.Count < 1)
            {
                MessageBox.Show("No hay turnos para enviar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            DialogResult result = MessageBox.Show("¿Enviar TODOS los recordatorios, incluso los que ya fueron enviados?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result != DialogResult.OK)
            {
                MessageBox.Show("Operación cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            await EnviarMensajesWhatsApp(turnosPendientes);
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

        private async void EnviarPendientes_Click(object sender, EventArgs e)
        {
            if(dgvRecordatorios.Rows.Count < 1)
            {
                MessageBox.Show("No hay turnos para enviar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            List<TurnoBE> turnosEnviar = turnosPendientes.Where(t => t.Recordatorio == EstadosRecordatorio.Pendiente).ToList();
            await EnviarMensajesWhatsApp(turnosEnviar);
        }

        private async void btnEnviarSeleccion_Click(object sender, EventArgs e)
        {
            if (dgvRecordatorios.Rows.Count < 1)
            {
                MessageBox.Show("No hay turnos para enviar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (dgvRecordatorios.SelectedRows.Count < 1)
            {
                MessageBox.Show("¡No hay turnos seleccionados!", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            List<TurnoBE> turnosEnviar = new List<TurnoBE>();

            foreach (DataGridViewRow row in dgvRecordatorios.SelectedRows)
            {
                TurnoBE turno = turnosPendientes.Find(t => t.ID == Convert.ToInt32(row.Cells["ID"].Value));
                turnosEnviar.Add(turno);
            }

            await EnviarMensajesWhatsApp(turnosEnviar);
            
        }
    }
}
