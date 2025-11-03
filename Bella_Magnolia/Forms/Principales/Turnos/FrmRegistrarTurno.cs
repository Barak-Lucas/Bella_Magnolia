using L1_GUI.Forms.Pop_Ups;
using L1_GUI.Forms.Pop_Ups.Modificadores;
using L1_GUI.Forms.Pop_Ups.Turnos;
using L2_BE;
using L3_BL;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using Estados = L2_BE.TurnoBE.EstadosTurno;

namespace L1_GUI.Forms.Principales
{
    public partial class FrmRegistrarTurno : Form
    {
        Form frmBienvenida;
        List<ServicioBE> serviciosDisponibles;
        List<EmpleadaBE> empleadas;
        List<TurnoBE> listaTurnos;

        ServicioBL blServicio;
        ClienteBL blCliente;
        TurnoBL blTurno;
        EmpleadaBL blEmpleada;
        public FrmRegistrarTurno(Form pFormPadre)
        {
           

            try
            {
                InitializeComponent();
                this.frmBienvenida = pFormPadre;
                this.blServicio = new ServicioBL();
                this.blCliente = new ClienteBL();
                this.blTurno = new TurnoBL();
                this.blEmpleada = new EmpleadaBL();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmRegistrarTurno_Load(object sender, EventArgs e)
        {

            try
            {

                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;

                dgvTurnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                this.dtpFecha.MinDate = DateTime.Now;
                this.dtpFecha.CustomFormat = "dd/MMM/yyyy";
                this.dtpFecha.Format = DateTimePickerFormat.Custom;
                this.dtpHora.CustomFormat = "HH:mm";
                this.dtpHora.Format = DateTimePickerFormat.Custom;
                this.dtpHora.Value = DateTime.Now;

                serviciosDisponibles = blServicio.ConsultarServicios().Where(s => s.Activo).ToList();
                empleadas = blEmpleada.ConsultarEmpleadas().Where(e => e.Activo).ToList();
                cmbEmpleada.DataSource = empleadas;
                cmbServicio.DataSource = serviciosDisponibles;


                RefrescarDGV();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {

            try
            {

                FrmBuscarCliente frmBuscar = new FrmBuscarCliente(this);
                frmBuscar.ShowDialog();

                ClienteBE clienteTurno = frmBuscar.clienteSeleccionado;

                if (clienteTurno != null)
                {
                    this.txtNumeroCliente.Text = clienteTurno.Numero;
                    this.txtNombreCliente.Text = $"{clienteTurno.Nombre} {clienteTurno.Apellido}";
                    this.txtWhatsApp.Text = clienteTurno.WhatsApp;
                }
                else
                {
                    this.txtNumeroCliente.Text = string.Empty;
                    this.txtNombreCliente.Text = string.Empty;
                }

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
                if (string.IsNullOrEmpty(txtNumeroCliente.Text))
                {
                    MessageBox.Show("No hay cliente seleccionado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (string.IsNullOrEmpty(cmbServicio.Text))
                {
                    MessageBox.Show("No hay un servicio seleccionado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (string.IsNullOrEmpty(cmbServicio.Text))
                {
                    MessageBox.Show("No hay empleada seleccionada", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                ClienteBE cliente = blCliente.BuscarCliente(txtNumeroCliente.Text);
                ServicioBE servicio = (ServicioBE)cmbServicio.SelectedValue;
                EmpleadaBE empleada = (EmpleadaBE)cmbEmpleada.SelectedValue;
                DateOnly fecha = new DateOnly(dtpFecha.Value.Year, dtpFecha.Value.Month, dtpFecha.Value.Day);
                TimeOnly hora = new TimeOnly(dtpHora.Value.Hour, dtpHora.Value.Minute);

                TurnoBE turno = new TurnoBE(cliente, servicio, empleada, fecha, hora);



                DialogResult result = MessageBox.Show("Confirme el turno a crear:\r" +
                                                      $"Fecha:      {fecha.ToString("dd 'de' MMMM")}\r" +
                                                      $"Hora:       {hora.ToString("HH:mm'hs'")}\r" +
                                                      $"Servicio:   {servicio.ToString()}\r" +
                                                      $"Cliente:    {cliente.ToString()}\r" +
                                                      $"Atiende:   {empleada.ToString()}", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result != DialogResult.OK)
                {
                    MessageBox.Show("Registro del turno cancelado", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }


                TurnoBE turnoExistente = blTurno.Alta(turno);

                if (turnoExistente != null)
                {
                    MessageBox.Show($"Ya existe un turno ese día y a esa hora.\r" +
                                    $"Turno existente: {turnoExistente.Servicio.Nombre}\r" +
                                    $"Día y hora: {turnoExistente.Fecha.ToString("dd 'de' MMMM")} {turnoExistente.Hora.ToString("'a las' HH: mm'hs'")}\r" +
                                    $"Atiende: {turnoExistente.Empleada.ToString()}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                MessageBox.Show("Turno registrado", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefrescarDGV();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void cmbServicio_SelectedValueChanged(object sender, EventArgs e)
        {

            try
            {
                if (cmbServicio.Items.Count > 0)
                {
                    ServicioBE servicioSeleccionado = (ServicioBE)cmbServicio.SelectedValue;
                    this.txtPrecio.Text = servicioSeleccionado.Precio.ToString("C");

                }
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
                listaTurnos = blTurno.ConsultarTurnosPendientes();

                this.dgvTurnos.DataSource = null;
                this.dgvTurnos.DataSource = listaTurnos;
                this.dgvTurnos.Refresh();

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

        bool ajustando = false;

        private void dtpHora_ValueChanged(object sender, EventArgs e)
        {
            if (ajustando) return;

            DateTime valor = dtpHora.Value;

            // Redondeo a 30 minutos
            int minutos = valor.Minute;
            int nuevoMinuto = 0;

            if (minutos == 1 || minutos == 59)
            {
                nuevoMinuto = 30;
            }
            else
            {
                nuevoMinuto = 0;
            }

            ajustando = true;
            dtpHora.Value = new DateTime(valor.Year, valor.Month, valor.Day, valor.Hour, nuevoMinuto, 0);
            ajustando = false;
        }

        private void FrmRegistrarTurno_FormClosed(object sender, FormClosedEventArgs e)
        {

            try
            {
                frmBienvenida.Show();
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
                DataGridViewSelectedRowCollection turnosSeleccionados = dgvTurnos.SelectedRows;

                FrmFinalizador frmFinalizador = new FrmFinalizador(turnosSeleccionados);
                frmFinalizador.ShowDialog();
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

        private void btnModificar_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvTurnos.SelectedRows.Count > 1)
                {
                    MessageBox.Show("No es posible modificar varios turnos al mismo tiempo." +
                                    "\rPor favor, seleccione un único turno.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                else if (dgvTurnos.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Seleccione un turno  primero.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int turnoID = Convert.ToInt32(dgvTurnos.SelectedRows[0].Cells["ID"].Value);
                TurnoBE turnoModif = blTurno.BuscarTurno(turnoID);

                FrmModificarTurno frmModifTurno = new FrmModificarTurno(turnoModif);
                frmModifTurno.ShowDialog();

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
                dgvTurnos.DataSource = null;

                dgvTurnos.DataSource = listaTurnos.OrderBy(t => t.Fecha).ToList();
                dgvTurnos.Refresh();
                ConfigurarVistaDGV();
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
                dgvTurnos.DataSource = null;

                dgvTurnos.DataSource = listaTurnos.OrderBy(t => t.Servicio.ToString()).ToList();
                dgvTurnos.Refresh();
                ConfigurarVistaDGV();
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

                dgvTurnos.DataSource = null;
                dgvTurnos.DataSource = (from t in listaTurnos where (reNombre.IsMatch(t.Cliente.ToString()) || reNombre.IsMatch(t.Cliente.Numero)) && t.Estado == Estados.Pendiente select t).ToList();
                dgvTurnos.Refresh();
                ConfigurarVistaDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscarPorServicio_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                string patron = txtBuscarPorServicio.Text.Trim();
                Regex reNombre = new Regex(patron, RegexOptions.IgnoreCase);

                dgvTurnos.DataSource = null;
                dgvTurnos.DataSource = (from t in listaTurnos where (reNombre.IsMatch(t.Servicio.ToString()) || reNombre.IsMatch(t.Servicio.Numero)) && t.Estado == Estados.Pendiente select t).ToList();
                dgvTurnos.Refresh();
                ConfigurarVistaDGV();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
