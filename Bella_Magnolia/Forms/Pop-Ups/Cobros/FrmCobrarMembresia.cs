using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using L1_GUI.Properties;
using L2_BE;
using L3_BL;
using System.Diagnostics;
using System.Globalization;

namespace L1_GUI.Forms.Pop_Ups
{
    public partial class FrmCobrarMembresia : Form
    {
        public bool CobroEfectuado { get; private set; }

        MembresiaBL blMembresia;
        FacturaBL blFactura;
        MetodoPagoBL blMetodo;
        DescuentoBL blDescuento;
        MembresiaBE membresia;
        DescuentoBE descuentoSeleccionado;
        MetodoPagoBE metodoSeleccionado;
        ClienteBE clienteSeleccionado;

        decimal total = 0M;
        decimal subtotal = 0M;
        decimal recargoEfectivo = 0m;
        decimal descuentoEfectivo = 0m;
        decimal valorMembresia;
        bool darDeAlta;

        public FrmCobrarMembresia(MembresiaBE pMembresia, decimal pValor, bool darDeAltaMembresia)
        {

            try
            {
                InitializeComponent();
                this.blFactura = new FacturaBL();
                this.membresia = pMembresia;
                this.blDescuento = new DescuentoBL();
                this.blMetodo = new MetodoPagoBL();
                this.valorMembresia = pValor;
                this.blMembresia = new MembresiaBL();
                this.darDeAlta = darDeAltaMembresia;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void FrmCobrarMembresia_Load(object sender, EventArgs e)
        {

            try
            {
                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;

                ConfigurarComponentes();
                CalcularTotal();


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
                this.subtotal = valorMembresia;
                // Evitar valores nulos o inconsistentes
                decimal subtotalEfectivo = Math.Max(subtotal, 0);

                // Descuento y recargo opcionales
                decimal porcentajeDescuento = descuentoSeleccionado?.Porcentaje ?? 0M;
                decimal porcentajeRecargo = metodoSeleccionado?.Recargo ?? 0M;

                // No permitir base negativa
                if (subtotalEfectivo < 0)
                    subtotalEfectivo = 0;

                // Cálculo de montos
                descuentoEfectivo = subtotalEfectivo * (porcentajeDescuento / 100M);
                recargoEfectivo = subtotalEfectivo * (porcentajeRecargo / 100M);

                // Total general
                total = subtotalEfectivo - descuentoEfectivo + recargoEfectivo;

                // Mostrar total
                lblTotal.Text = total.ToString("C");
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
                cmbMetodo.DataSource = blMetodo.ConsultarMetodosPago().Where(m => m.Activo).OrderBy(m => m.Recargo).ToList();
                cmbCliente.DataSource = new List<ClienteBE> { membresia.Cliente };

                lblSubtotal.Text = valorMembresia.ToString("C2");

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

                if (clienteSeleccionado == null)
                {

                    MessageBox.Show("Seleccione al cliente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                DialogResult result = MessageBox.Show("Confirme operación:\r" +
                                                     $"Método de pago: {metodoSeleccionado.Nombre}\r" +
                                                     $"Recargo: {metodoSeleccionado.Recargo}%\r" +
                                                     $"Descuento: {descuentoSeleccionado.Porcentaje}%\r" +
                                                     $"Total a cobrar: {total.ToString("C2")}", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result != DialogResult.OK)
                {

                    MessageBox.Show("Operación cancelada", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                FacturaMembresiaBE facturaMembresiaBE = new FacturaMembresiaBE(membresia, membresia.Cliente, metodoSeleccionado, descuentoSeleccionado, "Membresía V.I.P.", subtotal, total);
                CobroEfectuado = true;
                

                if (darDeAlta)
                {
                    membresia.ID = blMembresia.Alta(membresia);
                }

                blFactura.Alta(facturaMembresiaBE);
                ImprimirFacturaMembresia(facturaMembresiaBE);
                this.Close();
            }
            catch (Exception ex)
            {
                CobroEfectuado = false;
                MessageBox.Show("Hubo un problema a la hora de crear la factura y/o dar de alta la membresía. Contacte con el administrador del sistema\r" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ImprimirFacturaMembresia(FacturaMembresiaBE pFactura)
        {

            SaveFileDialog guardarDialog = new SaveFileDialog();
            guardarDialog.FileName = $"Factura N° [{pFactura.Numero}] [MEMBRESÍA] -  [{pFactura.Cliente.ToString()}].pdf";

            string plantillaHTML = Resources.FACTURA_BM_MEMBRESIA_V2.ToString();
            plantillaHTML = plantillaHTML.Replace("@NUMEROFACTURA", pFactura.Numero);
            plantillaHTML = plantillaHTML.Replace("@CLIENTE", pFactura.Cliente.ToString());
            plantillaHTML = plantillaHTML.Replace("@MEMB", pFactura.Membresia.Numero.ToString());
            plantillaHTML = plantillaHTML.Replace("@VALIDA", pFactura.Fecha.ToString("dd/MM/yyyy"));
            plantillaHTML = plantillaHTML.Replace("@VENCE", pFactura.Membresia.Vencimiento.ToString("dd/MM/yyyy"));
            plantillaHTML = plantillaHTML.Replace("@DETALLES", pFactura.Concepto);
            plantillaHTML = plantillaHTML.Replace("@SUBTOTAL", pFactura.SubTotal.ToString("C2"));
            plantillaHTML = plantillaHTML.Replace("@MÉTODO", pFactura.MetodoPago.Nombre);
            plantillaHTML = plantillaHTML.Replace("@RECARGO", $"[{pFactura.MetodoPago.Nombre} {pFactura.MetodoPago.Recargo.ToString("##'%'")}] +{recargoEfectivo.ToString("C2")}");
            plantillaHTML = plantillaHTML.Replace("@DESCUENTO", $"[{pFactura.DescuentoAplicado.Nombre} {pFactura.DescuentoAplicado.Porcentaje.ToString("##'%'")}] -{descuentoEfectivo.ToString("C2")}");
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

        private void cmbMetodo_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

                this.metodoSeleccionado = (MetodoPagoBE)cmbMetodo.SelectedValue;
                this.lblRecargo.Text = $"{metodoSeleccionado.Recargo}%";

                CalcularTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {
                this.clienteSeleccionado = (ClienteBE)cmbCliente.SelectedValue;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
