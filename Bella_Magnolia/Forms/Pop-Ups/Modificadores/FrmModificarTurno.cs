using System.Data;
using System.Globalization;
using L2_BE;
using L3_BL;

namespace L1_GUI.Forms.Pop_Ups.Modificadores
{
    public partial class FrmModificarTurno : Form
    {
        TurnoBE turnoModif;
        List<ServicioBE> serviciosDisponibles;
        List<EmpleadaBE> empleadas;

        EmpleadaBL blEmpleada;
        ServicioBL blServicio;
        ClienteBL blCliente;
        TurnoBL blTurno;

        public FrmModificarTurno(TurnoBE pTurnoModif)
        {
           


            try
            {
                InitializeComponent();
                this.blServicio = new ServicioBL();
                this.turnoModif = pTurnoModif;
                this.blCliente = new ClienteBL();
                this.blTurno = new TurnoBL();
                this.blEmpleada = new EmpleadaBL();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmModificarTurno_Load(object sender, EventArgs e)
        {
            try
            {

                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;



                this.dtpFecha.MinDate = DateTime.Now;
                this.dtpFecha.CustomFormat = "dd/MMM/yyyy";
                this.dtpFecha.Format = DateTimePickerFormat.Custom;
                this.dtpHora.CustomFormat = "HH:mm";
                this.dtpHora.Format = DateTimePickerFormat.Custom;
                this.dtpHora.Value = DateTime.Now;


                serviciosDisponibles = blServicio.ConsultarServicios().Where(s => s.Activo).ToList();
                empleadas = blEmpleada.ConsultarEmpleadas().Where(e => e.Activo).ToList();

                this.cmbServicio.DataSource = serviciosDisponibles;
                this.cmbEmpleada.DataSource = empleadas;


                //Llenar el formulario con el objeto a modificar.
                this.txtNumeroCliente.Text = turnoModif.Cliente.Numero;
                this.txtNombreCliente.Text = $"{turnoModif.Cliente.Nombre} {turnoModif.Cliente.Apellido}";
                this.txtPrecio.Text = turnoModif.Servicio.Precio.ToString("C");
                this.txtWhatsApp.Text = turnoModif.Cliente.WhatsApp;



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

                ServicioBE servicio = (ServicioBE)cmbServicio.SelectedValue;
                EmpleadaBE empleada = (EmpleadaBE)cmbEmpleada.SelectedValue;
                DateOnly fecha = new DateOnly(dtpFecha.Value.Year, dtpFecha.Value.Month, dtpFecha.Value.Day);
                TimeOnly hora = new TimeOnly(dtpHora.Value.Hour, dtpHora.Value.Minute);


                DialogResult result = MessageBox.Show("Confirme modificación" +
                                                     $"Servicio: {turnoModif.Servicio.Nombre} ➡ {servicio.Nombre}\r" +
                                                     $"Fecha:    {turnoModif.Fecha.ToString("dd 'de' MMMM")} ➡ {fecha.ToString("dd 'de' MMMM")}\r" +
                                                     $"Hora:     {turnoModif.Hora.ToString("HH:mm'hs'")} ➡ {hora.ToString("HH:mm'hs'")}\r" +
                                                     $"Atiende:  {turnoModif.Empleada} ➡ {empleada}", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result != DialogResult.OK)
                {
                    MessageBox.Show("Modificación cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                TurnoBE nuevosDatos = new TurnoBE(turnoModif.Cliente, servicio, empleada, fecha, hora);

                blTurno.Modificar(turnoModif.ID, nuevosDatos);

                MessageBox.Show("Modificación exitosa", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
