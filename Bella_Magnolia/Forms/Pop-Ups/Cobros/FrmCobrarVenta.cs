using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using L1_GUI.Properties;
using L2_BE;
using L3_BL;
using L4_ORM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace L1_GUI.Forms.Pop_Ups.Cobros
{
    public partial class FrmCobrarVenta : Form
    {
        FacturaBL blFactura;
        MetodoPagoBL blMetodo;
        DescuentoBL blDescuento;
        DescuentoBE descuentoSeleccionado;
        MetodoPagoBE metodoSeleccionado;
        ClienteBE clienteSeleccionado;
        List<ItemCarritoBE> carrito;
        UsuarioBE usuarioLoggeado;

        decimal total = 0M;
        decimal subtotal = 0M;
        decimal recargoEfectivo = 0m;
        decimal descuentoEfectivo = 0m;
        string concepto;
        decimal valorMembresia;
        public bool CobroEfectuado { get; private set; }

        public FrmCobrarVenta(List<ItemCarritoBE> pCarrito, ClienteBE clienteVenta, UsuarioBE pUsuarioLoggeado)
        {

            try
            {
                InitializeComponent();
                this.clienteSeleccionado = clienteVenta;
                this.carrito = pCarrito;
                this.usuarioLoggeado = pUsuarioLoggeado;

                this.blFactura = new FacturaBL();
                this.blDescuento = new DescuentoBL();
                this.blMetodo = new MetodoPagoBL();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void FrmCobrarVenta_Load(object sender, EventArgs e)
        {
            try
            {
                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;

                foreach (ItemCarritoBE item in carrito)
                {
                    subtotal += item.Precio;
                    concepto += $"{item.Producto.Nombre} [{item.Cantidad}] - Valor unitario: {item.PrecioUnitario.ToString("C2")} - Total [{item.Precio.ToString("C2")}]\r\n";
                }

                CalcularTotal();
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
                cmbMetodo.DataSource = blMetodo.ConsultarMetodosPago().Where(m => m.Activo).OrderBy(m => m.Recargo).ToList();

                lblSubtotal.Text = subtotal.ToString("C2");
                txtCliente.Text = clienteSeleccionado == null ? "Sin cliente" : clienteSeleccionado.ToString();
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCobrar_Click(object sender, EventArgs e)
        {
            try
            {

                DialogResult result = MessageBox.Show("Confirme venta:\r" +
                                                     $"Método de pago: {metodoSeleccionado.Nombre}\r" +
                                                     $"Recargo: {metodoSeleccionado.Recargo}%\r" +
                                                     $"Descuento: {descuentoSeleccionado.Porcentaje}%\r" +
                                                     $"Total a cobrar: {total.ToString("C2")}", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result != DialogResult.OK)
                {

                    MessageBox.Show("Operación cancelada", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                FacturaVentaBE factura = new FacturaVentaBE(carrito, clienteSeleccionado, metodoSeleccionado, descuentoSeleccionado, usuarioLoggeado, concepto, subtotal, total);

                blFactura.Alta(factura);
                ImprimirFacturaVenta(factura);
                this.CobroEfectuado = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hubo un problema a la hora de crear la factura. Contacte con el administrador del sistema\r" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ImprimirFacturaVenta(FacturaVentaBE pFactura)
        {
            SaveFileDialog guardarDialog = new SaveFileDialog();
            guardarDialog.FileName = $"Factura N° [{pFactura.Numero}] - [{pFactura.Cliente.ToString()}].pdf";

            string nombreCliente = pFactura.Cliente == null ? "Cliente no registrado" : pFactura.Cliente.ToString();

            //HTML NO ACELTA \r ni \n
            string conceptoHTML = HttpUtility.HtmlEncode(pFactura.Concepto).Replace("\r\n", "<br />").Replace("\n", "<br />").Replace("\r", "<br />");
            //Reemplazar campos en la plantilla
            string plantillaHTML = Resources.FACTURA_BM_VENTA_V1.ToString();
            plantillaHTML = plantillaHTML.Replace("@NUMEROFACTURA", pFactura.Numero);
            plantillaHTML = plantillaHTML.Replace("@CLIENTE", nombreCliente);
            plantillaHTML = plantillaHTML.Replace("@VEND", usuarioLoggeado.Nombre);
            plantillaHTML = plantillaHTML.Replace("@FECHA", pFactura.Fecha.ToString("dd/MM/yyyy HH:mm:ss"));
            plantillaHTML = plantillaHTML.Replace("@DETALLES", conceptoHTML);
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

    }
}
