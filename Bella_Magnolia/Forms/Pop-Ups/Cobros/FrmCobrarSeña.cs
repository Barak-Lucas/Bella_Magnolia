using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using L1_GUI.Properties;
using L2_BE;
using L3_BL;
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
    public partial class FrmCobrarSeña : Form
    {
        ClienteBL blCliente;
        ClienteBE clienteSeleccionado;
        FacturaBL blFactura;
        public FrmCobrarSeña()
        {
           


            try
            {
                InitializeComponent();
                this.blCliente = new ClienteBL();
                this.blFactura = new FacturaBL();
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

                clienteSeleccionado = frmBuscar.clienteSeleccionado;

                if (clienteSeleccionado != null)
                {
                    this.txtNumeroCliente.Text = clienteSeleccionado.Numero;
                    this.txtNombreCliente.Text = $"{clienteSeleccionado.Nombre} {clienteSeleccionado.Apellido}";
                }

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

                bool señaOK = Decimal.TryParse(txtSeña.Text, out decimal pSeña);
                if (!señaOK || pSeña <= 0)
                {

                    MessageBox.Show("El valor de la seña ingresada no es válido", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (string.IsNullOrEmpty(txtNumeroCliente.Text))
                {
                    MessageBox.Show("Seleccione un cliente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (blFactura.BuscarSeñaCliente(clienteSeleccionado).Any(seña => seña.Estado == FacturaSeñaBE.EstadoSeña.Pendiente))
                {
                    MessageBox.Show("Cliente ya cuenta con una seña pendiente de cobro", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (pSeña > 50000)
                {

                    DialogResult result = MessageBox.Show($"Está a punto de registrar una seña de {pSeña.ToString("C2")}\r" +
                                                          $"¿Está completamente seguro??", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if (result != DialogResult.OK)
                    {

                        MessageBox.Show("Operación cancelada", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                }
                

                FacturaSeñaBE factura = new FacturaSeñaBE(clienteSeleccionado, txtConcepto.Text, pSeña);
                blFactura.Alta(factura);
                ImprimirFacturaSeña(factura);

                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ImprimirFacturaSeña(FacturaSeñaBE pFactura)
        {

            SaveFileDialog guardarDialog = new SaveFileDialog();
            guardarDialog.FileName = $"Factura N° [{pFactura.Numero}] [SEÑA] -  [{pFactura.Cliente.ToString()}].pdf";

            string plantillaHTML = Resources.FACTURA_BM_SEÑA_V1.ToString();
            plantillaHTML = plantillaHTML.Replace("@NUMEROFACTURA", pFactura.Numero);
            plantillaHTML = plantillaHTML.Replace("@CLIENTE", pFactura.Cliente.ToString());
            plantillaHTML = plantillaHTML.Replace("@FECHA", pFactura.Fecha.ToString("dd/MM/yyyy    HH:mm:ss"));
            plantillaHTML = plantillaHTML.Replace("@DETALLES", pFactura.Concepto);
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

        private void txtSeña_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(e.KeyChar <= 57 && e.KeyChar >= 48) && (e.KeyChar != (char)Keys.Back))
            {
                e.KeyChar = (char)Keys.None;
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

        private void FrmCobrarSeña_Load(object sender, EventArgs e)
        {

            try
            {
                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;

                this.txtConcepto.Text = "Seña";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
        }
    }
}
