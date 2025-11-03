using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using L1_GUI.Properties;
using L2_BE;
using L3_BL;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Web;
using System.Windows.Forms;
using static L2_BE.TurnoBE;


namespace L1_GUI.Forms.Pop_Ups
{
    public partial class FrmTotalizar : Form
    {
        //listaTurnos se usa para calcular asistencias y cantidad de turnos del cliente
        List<TurnoBE> listaTurnos;

        List<TurnoBE> turnosCobrar;
        List<ClienteBE> clientes;
        List<ServicioBE> serviciosDeLosTurnos;
        List<TurnoBE> turnosRemovidos;
        ComboBE comboClienteSeleccionado;

        FacturaBL blFactura;
        TurnoBL blTurno;
        DescuentoBL blDescuento;
        MetodoPagoBL blMetodo;
        DescuentoBE descuentoSeleccionado;
        MetodoPagoBE metodoSeleccionado;
        ClienteBL blCliente;
        FacturaSeñaBE facturaSeña;
        ClienteBE clienteSeleccionado;
        ComboBL blCombo;

        decimal descontadoCombo = 0M;
        decimal total = 0M;
        decimal subtotal = 0M;
        decimal recargoEfectivo = 0m;
        decimal descuentoEfectivo = 0m;
        string concepto;
        decimal seña = 0M;

        public FrmTotalizar(List<TurnoBE> pTurnosCobrar)
        {


            try
            {
                InitializeComponent();
                this.turnosCobrar = pTurnosCobrar;
                this.blDescuento = new DescuentoBL();
                this.blMetodo = new MetodoPagoBL();
                this.blCliente = new ClienteBL();
                this.blCombo = new ComboBL();
                this.blTurno = new TurnoBL();
                this.blFactura = new FacturaBL();
                this.listaTurnos = blTurno.ConsultarTurnos();
                this.serviciosDeLosTurnos = new List<ServicioBE>();
                this.turnosRemovidos = new List<TurnoBE>();
                this.clientes = new List<ClienteBE>();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmTotalizar_Load(object sender, EventArgs e)
        {

            try
            {
                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;

                ConfigurarComponentes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarComponentes()
        {

            try
            {

                cmbDto.DataSource = blDescuento.ConsultarDescuentos().Where(d => d.Activo).OrderBy(d => d.Porcentaje).ToList();
                cmbMetodos.DataSource = blMetodo.ConsultarMetodosPago().Where(m => m.Activo).OrderBy(m => m.Recargo).ToList();

                RefrescarDGVCobro(turnosCobrar);
                RefrescarDGVCombo();
                CalcularSubtotal();
                CalcularTotal();

                this.label1.Text += $"[{turnosCobrar.Count}] SERVICIOS";
                this.lblSubtotal.Text = subtotal.ToString("C");
                this.cmbCliente.DataSource = clientes;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalcularSubtotal()
        {
            subtotal = 0m;
            descontadoCombo = 0;
            StringBuilder conceptoSb = new StringBuilder();
            serviciosDeLosTurnos.Clear();
            lblCombo.Text = "";

            foreach (TurnoBE turno in turnosCobrar)
            {
                conceptoSb.Append($"{turno.NumeroTurno} ----- {turno.Servicio.Nombre} ----- {turno.Fecha.ToString("dd/MM/yy")} ----- $  {turno.Servicio.Precio.ToString("N2")} {Environment.NewLine}");
                subtotal += turno.Servicio.Precio;

                serviciosDeLosTurnos.Add(turno.Servicio);

                if (!clientes.Any(c => c.ID == turno.Cliente.ID))
                    clientes.Add(turno.Cliente);
            }



            foreach (TurnoBE turno in turnosRemovidos)
            {
                conceptoSb.Append($"{turno.NumeroTurno} ----- {turno.Servicio.Nombre} ----- {turno.Fecha.ToString("dd/MM/yy")} ----- $ (-) {turno.Servicio.Precio.ToString("N2")} [DESCONTADO POR COMBO] {Environment.NewLine}");
                descontadoCombo += turno.Servicio.Precio;
            }

            concepto = conceptoSb.ToString();
            lblCombo.Text = $"(-) {descontadoCombo.ToString("C2")}";
        }

        private void RefrescarDGVCobro(List<TurnoBE> pLista)
        {

            try
            {
                this.dgvCobro.DataSource = null;
                this.dgvCobro.DataSource = pLista;
                this.dgvCobro.Refresh();
                this.dgvCobro.Columns["ID"].Visible = false;
                dgvCobro.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void RefrescarDGVCombo()
        {

            try
            {
                if (clienteSeleccionado != null && clienteSeleccionado.VIP)
                {

                    if (comboClienteSeleccionado != null && comboClienteSeleccionado.Servicios != null && comboClienteSeleccionado.Servicios.Count > 0)
                    {
                        lblSinCombo.Visible = false;
                        dgvCombo.Enabled = true;
                        lblNoEs.Visible = false;

                        dgvCombo.DataSource = comboClienteSeleccionado.Servicios;

                        foreach (DataGridViewRow row in dgvCombo.Rows)
                        {
                            string numeroServicio = Convert.ToString(row.Cells["Numero"].Value);

                            if (Convert.ToBoolean(row.Cells["Consumido"].Value))
                            {
                                row.DefaultCellStyle.BackColor = Color.Gray;
                            }
                            else if (!turnosCobrar.Any(x => x.Servicio.Numero == numeroServicio))
                            {
                                row.DefaultCellStyle.BackColor = Color.Gray;
                            }
                            else
                            {
                                row.DefaultCellStyle.BackColor = Color.LightGreen;
                            }

                        }

                        ConfigurarVistaDGVCombo();
                        this.dgvCombo.ClearSelection();
                    }
                    else
                    {
                        dgvCombo.Enabled = false;
                        lblSinCombo.Visible = true;
                    }

                }
                else
                {
                    dgvCombo.DataSource = null;
                    dgvCombo.Enabled = false;
                    lblNoEs.Visible = true;
                    lblSinCombo.Visible = false;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarVistaDGVCombo()
        {

            try
            {
                this.dgvCombo.Columns["ID"].Visible = false;
                this.dgvCombo.Columns["Descripcion"].Visible = false;
                this.dgvCombo.Columns["Precio"].Visible = false;
                this.dgvCombo.Columns["Activo"].Visible = false;
                this.dgvCombo.Columns["Nombre"].Width = 150;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalcularTotal()
        {
            try
            {
                // Evitar valores nulos o inconsistentes
                decimal subtotalEfectivo = Math.Max(subtotal, 0);
                decimal señaEfectiva = Math.Max(seña, 0);

                // Descuento y recargo opcionales
                decimal porcentajeDescuento = descuentoSeleccionado?.Porcentaje ?? 0M;
                decimal porcentajeRecargo = metodoSeleccionado?.Recargo ?? 0M;

                decimal baseCalculo = subtotalEfectivo - señaEfectiva ;

                // No permitir base negativa
                if (baseCalculo < 0)
                    baseCalculo = 0;

                // Cálculo de montos
                descuentoEfectivo = baseCalculo * (porcentajeDescuento / 100M);
                recargoEfectivo = baseCalculo * (porcentajeRecargo / 100M);

                // Total general
                total = baseCalculo - descuentoEfectivo + recargoEfectivo;

                // Mostrar total
                lblTotal.Text = total.ToString("C");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public void ImprimirFactura(FacturaBE pFactura)
        {
            ClienteBE cliente = blCliente.BuscarCliente(pFactura.Cliente.ID);

            //TasacionBE tasacionCobrar = bllTasacion.BuscarTasacion(factura.TasacionAsociadaID);

            SaveFileDialog guardarDialog = new SaveFileDialog();
            guardarDialog.FileName = $"Factura N° [{pFactura.Numero}] - [{cliente.ToString()}].pdf";


            //HTML NO ACELTA \r ni \n
            string conceptoHTML = HttpUtility.HtmlEncode(pFactura.Concepto).Replace("\r\n", "<br />").Replace("\n", "<br />").Replace("\r", "<br />");
            //Reemplazar campos en la plantilla
            string plantillaHTML = Resources.FACTURA_BM_VER_2.ToString();
            plantillaHTML = plantillaHTML.Replace("@NUMEROFACTURA", pFactura.Numero);
            plantillaHTML = plantillaHTML.Replace("@CLIENTE", cliente.ToString());
            plantillaHTML = plantillaHTML.Replace("@FECHA", pFactura.Fecha.ToString("dd/MM/yyyy HH:mm:ss"));
            plantillaHTML = plantillaHTML.Replace("@SERVICIOS", CantidadServicios(cliente.ID).ToString());
            plantillaHTML = plantillaHTML.Replace("@ASIST", CalcularAsistenciaCliente(cliente.ID).ToString("##'%'"));
            plantillaHTML = plantillaHTML.Replace("@DETALLES", conceptoHTML);
            plantillaHTML = plantillaHTML.Replace("@SUBTOTAL", pFactura.SubTotal.ToString("C2"));
            plantillaHTML = plantillaHTML.Replace("@MÉTODO", pFactura.MetodoPago.Nombre);
            plantillaHTML = plantillaHTML.Replace("@RECARGO", $"[{pFactura.MetodoPago.Nombre} {pFactura.MetodoPago.Recargo.ToString("##'%'")}] +{recargoEfectivo.ToString("C2")}");
            plantillaHTML = plantillaHTML.Replace("@DESCUENTO", $"[{pFactura.DescuentoAplicado.Nombre} {pFactura.DescuentoAplicado.Porcentaje.ToString("##'%'")}] -{descuentoEfectivo.ToString("C2")}");
            plantillaHTML = plantillaHTML.Replace("@SEÑA", $"-{seña.ToString("C2")}");
            plantillaHTML = plantillaHTML.Replace("@TOTAL", pFactura.Total.ToString("C2"));


            if (guardarDialog.ShowDialog() == DialogResult.OK)
            {
                using (FileStream stream = new FileStream(guardarDialog.FileName, FileMode.Create))
                {
                    Document documentoPDF = new Document(PageSize.A4);

                    PdfWriter escritor = PdfWriter.GetInstance(documentoPDF, stream);
                    documentoPDF.Open();

                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Resources.Logo, System.Drawing.Imaging.ImageFormat.Png);
                    logo.ScaleToFit(90, 90);
                    logo.Alignment = iTextSharp.text.Image.UNDERLYING;
                    logo.SetAbsolutePosition(documentoPDF.LeftMargin + 10, documentoPDF.Top - 78);
                    documentoPDF.Add(logo);


                    using (StringReader lector = new StringReader(plantillaHTML))
                    {
                        XMLWorkerHelper.GetInstance().ParseXHtml(escritor, documentoPDF, lector);
                    }

                    documentoPDF.Close();
                    stream.Close();
                }
                Process.Start(new ProcessStartInfo
                {
                    FileName = guardarDialog.FileName,
                    UseShellExecute = true
                });

            }
        }


        public decimal CalcularAsistenciaCliente(int pClienteID)
        {
            List<TurnoBE> turnosCliente = listaTurnos.Where(t => t.Cliente.ID == pClienteID && t.Estado != EstadosTurno.Pendiente).ToList();

            decimal cantidadTurnos = turnosCliente.Count;
            decimal turnosAsistidos = turnosCliente.Where(t => t.Estado == EstadosTurno.Realizado || t.Estado == EstadosTurno.Cobrado).ToList().Count;

            decimal asistencia = (turnosAsistidos / cantidadTurnos) * 100;

            return asistencia;
        }

        public int CantidadServicios(int pClienteID)
        {
            return listaTurnos.Where(t => t.Cliente.ID == pClienteID).ToList().Count;
        }

        private void cmbDto_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.descuentoSeleccionado = (DescuentoBE)cmbDto.SelectedValue;
                this.lblDescuento.Text = $"{descuentoSeleccionado.Porcentaje}%";

                CalcularTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbMetodos_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

                this.metodoSeleccionado = (MetodoPagoBE)cmbMetodos.SelectedValue;
                this.lblRecargo.Text = $"{metodoSeleccionado.Recargo}%";

                CalcularTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCobrar_Click_1(object sender, EventArgs e)
        {

            try
            {

                DialogResult result = MessageBox.Show("Confirme operación:\r" +
                                                     $"Servicios cobrados: {serviciosDeLosTurnos.Count}\r" +
                                                     $"Servicios descontados (Combo): {turnosRemovidos.Count}\r" +
                                                     $"Método de pago: {metodoSeleccionado.Nombre}\r" +
                                                     $"Recargo: {metodoSeleccionado.Recargo}%\r" +
                                                     $"Descuento: {descuentoSeleccionado.Porcentaje}%\r" +
                                                     $"Seña: {seña.ToString("C2")}\r" +
                                                     $"Total a cobrar: {total.ToString("C2")}", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result != DialogResult.OK)
                {

                    MessageBox.Show("Operación cancelada", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                ClienteBE cliente = (ClienteBE)cmbCliente.SelectedValue;
                FacturaBE factura = new FacturaBE(cliente, serviciosDeLosTurnos, metodoSeleccionado, descuentoSeleccionado, concepto, subtotal, total, facturaSeña);

                List<int> turnosCambiarEstado = turnosCobrar.Select(t => t.ID).ToList();
                turnosCambiarEstado.AddRange(turnosRemovidos.Select(t => t.ID).ToList());

                if (blTurno.CobrarTurnos(turnosCambiarEstado, EstadosTurno.Cobrado) != turnosCambiarEstado.Count)
                {

                    MessageBox.Show("Hubo inconsistencias a la hora de cambiar el estado de los turnos a \"Cobrado\".\r" +
                                    "Contacte con el administrador del sistema", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                if (turnosRemovidos.Count > 0)
                {
                    List<ServicioBE> serviciosConsumir = turnosRemovidos.Select(x => x.Servicio).ToList();
                    if (blCombo.ConsumirCombo(serviciosConsumir, comboClienteSeleccionado, clienteSeleccionado) != serviciosConsumir.Count)
                    {
                        MessageBox.Show("Hubo inconsistencias a la hora de consumir servicios del combo.\r" +
                                        "Contacte con el administrador del sistema", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }


                if (facturaSeña.ID != 0 && subtotal > 0M)
                    blFactura.ConsumirSeña(facturaSeña);

                blFactura.Alta(factura);
                ImprimirFactura(factura);


                MessageBox.Show("Cobro realizado", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbCliente_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            try
            {
                this.clienteSeleccionado = (ClienteBE)cmbCliente.SelectedValue;
                facturaSeña = blFactura.BuscarSeñaCliente(clienteSeleccionado).Where(f => f.Estado == FacturaSeñaBE.EstadoSeña.Pendiente).FirstOrDefault(new FacturaSeñaBE());
                this.txtSeña.Text = facturaSeña.ToString();
                comboClienteSeleccionado = blCombo.ConsultarComboCliente(clienteSeleccionado);
                descontadoCombo = 0;
                turnosCobrar.AddRange(turnosRemovidos);
                turnosRemovidos.Clear();
                lblCombo.Text = "- " + 0.ToString("C2");
                RefrescarDGVCombo();
                RefrescarDGVCobro(turnosCobrar);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSeña_TextChanged_1(object sender, EventArgs e)
        {

            try
            {
                if (!string.IsNullOrEmpty(txtSeña.Text))
                {
                    seña = Convert.ToDecimal(txtSeña.Text.Trim().Replace("$", ""));
                    CalcularTotal();
                }
                else
                {
                    seña = 0M;
                    CalcularTotal();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnLimpiar_Click(object sender, EventArgs e)
        {

            try
            {
                turnosCobrar.AddRange(turnosRemovidos);
                turnosRemovidos.Clear();

                comboClienteSeleccionado = blCombo.ConsultarComboCliente(clienteSeleccionado);
                RefrescarDGVCobro(turnosCobrar);
                RefrescarDGVCombo();
                CalcularSubtotal();
                CalcularTotal();
                dgvCombo.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCobro_SelectionChanged(object sender, EventArgs e)
        {

            try
            {
                if (dgvCobro.SelectedRows.Count > 0)
                {
                    if (dgvCobro.CurrentCell != null)
                    {
                        dgvCobro.CurrentCell = null;
                    }
                }
            }
            catch (Exception)
            {

            }


        }

        private void btnConsumir_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvCombo.SelectedRows.Count > 0)
                {
                    Color back = dgvCombo.CurrentCell.InheritedStyle.BackColor;
                    Boolean.TryParse(dgvCombo.SelectedRows[0].Cells["Consumido"].Value.ToString(), out bool bConsumido);

                    if (bConsumido)
                    {
                        MessageBox.Show("¡Este servicio del combo ya fue consumido!.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        dgvCombo.CurrentCell = null;
                        return;
                    }
                    else if (back.ToArgb() == Color.Gray.ToArgb())
                    {
                        MessageBox.Show("El servicio del combo seleccionado no es aplicable en este cobro.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        dgvCombo.CurrentCell = null;
                        return;
                    }
                    else
                    {
                        string servicioNum = dgvCombo.SelectedRows[0].Cells["Numero"].Value.ToString();
                        TurnoBE turnoRemove = turnosCobrar.FindLast(x => x.Servicio.Numero == servicioNum);
                        ServicioBE servicioRemove = comboClienteSeleccionado.Servicios.Find(x => x.Numero == servicioNum);

                        comboClienteSeleccionado.Servicios.Remove(servicioRemove);
                        turnosRemovidos.Add(turnoRemove);
                        turnosCobrar.Remove(turnoRemove);

                        dgvCombo.DataSource = null;

                        RefrescarDGVCobro(turnosCobrar);
                        RefrescarDGVCombo();
                        CalcularSubtotal();
                        CalcularTotal();

                        MessageBox.Show($"¡Combo aplicado!. Servicios descontados del cobro: [{turnosRemovidos.Count}]", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (lblNoEs.Visible)
                {

                    MessageBox.Show("Cliente no es vip", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                else
                {
                    MessageBox.Show("Debe seleccionar un servicio de la grilla del combo del cliente.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

    }
}
                                            