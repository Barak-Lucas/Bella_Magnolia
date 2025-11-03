using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using L1_GUI.Forms.Pop_Ups.Cobros;
using L1_GUI.Properties;
using L2_BE;
using L3_BL;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;

namespace L1_GUI.Forms.Principales.Cobros
{
    public partial class FrmHistoricoCobros : Form
    {
        FacturaBL blFactura;
        ClienteBL blCliente;
        List<FacturaBE> listaFacturas;
        decimal recargoEfectivo = 0m;
        decimal descuentoEfectivo = 0m;

        Form frmPadre;
        CultureInfo cultura;
        public FrmHistoricoCobros(Form pFrmPadre)
        {



            try
            {
                InitializeComponent();
                this.blCliente = new ClienteBL();
                this.blFactura = new FacturaBL();
                this.frmPadre = pFrmPadre;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmHistoricoCobros_Load(object sender, EventArgs e)
        {


            try
            {
                this.listaFacturas = blFactura.ConsultarFacturas();
                this.dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                this.dgvFacturas.MultiSelect = false;

                cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;

                RefrescarDGV(listaFacturas);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarDGV(List<FacturaBE> pLista)
        {

            try
            {
                this.dgvFacturas.DataSource = null;
                this.dgvFacturas.DataSource = pLista;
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
                this.dgvFacturas.Columns["ID"].Visible = false;
                this.dgvFacturas.Columns["MetodoPago"].HeaderText = "Metodo de pago";
                this.dgvFacturas.Columns["MetodoPago"].Width = 150;
                this.dgvFacturas.Columns["DescuentoAplicado"].HeaderText = "Descuento aplicado";
                this.dgvFacturas.Columns["Subtotal"].DefaultCellStyle.FormatProvider = cultura;
                this.dgvFacturas.Columns["Subtotal"].DefaultCellStyle.Format = "C2";
                this.dgvFacturas.Columns["Total"].DefaultCellStyle.FormatProvider = cultura;
                this.dgvFacturas.Columns["Total"].DefaultCellStyle.Format = "C2";

                foreach (DataGridViewRow row in dgvFacturas.Rows)
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmHistoricoCobros_FormClosed(object sender, FormClosedEventArgs e)
        {

            try
            {
                this.frmPadre.Show();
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
                RefrescarDGV(listaFacturas.OrderBy(f => f.Fecha).ToList());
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
                RefrescarDGV(listaFacturas.OrderByDescending(f => f.Fecha).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbImporte_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                RefrescarDGV(listaFacturas.OrderByDescending(f => f.Total).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {

            try
            {
                if (this.dgvFacturas.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar una factura para reimprimir", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvFacturas.SelectedRows[0].Cells["ID"].Value);
                FacturaBE factura = listaFacturas.Find(x => x.ID == id);

                if (factura is null)
                {

                    MessageBox.Show("La factura de la grilla no se encontró en la lista. Contacte al adminsitrador", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                ImprimirFactura(factura);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSeñas_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();
                FrmHistorialSeñas frmhistorialSeñas = new FrmHistorialSeñas(this);
                frmhistorialSeñas.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnMembresias_Click(object sender, EventArgs e)
        {
            try
            {
                this.Hide();
                FrmHistorialMembresias frmhistorialMem = new FrmHistorialMembresias(this);
                frmhistorialMem.ShowDialog();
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
            guardarDialog.FileName = $"Factura N° [{pFactura.Numero}] - [{cliente.ToString()}] - [REIMPRESA].pdf";


            //HTML NO ACELTA \r ni \n
            string conceptoHTML = HttpUtility.HtmlEncode($"[REIMPRESIÓN {DateTime.Now}] \r" + pFactura.Concepto).Replace("\r\n", "<br />").Replace("\n", "<br />").Replace("\r", "<br />");
            //Reemplazar campos en la plantilla
            string plantillaHTML = Resources.FACTURA_BM_VER_2.ToString();
            plantillaHTML = plantillaHTML.Replace("@NUMEROFACTURA", pFactura.Numero);
            plantillaHTML = plantillaHTML.Replace("@CLIENTE", cliente.ToString());
            plantillaHTML = plantillaHTML.Replace("@FECHA", pFactura.Fecha.ToString("dd/MM/yyyy"));
            plantillaHTML = plantillaHTML.Replace("@SERVICIOS", "NO DISPONIBLE");
            plantillaHTML = plantillaHTML.Replace("@ASIST", "NO DISPONIBLE");
            plantillaHTML = plantillaHTML.Replace("@DETALLES", conceptoHTML);
            plantillaHTML = plantillaHTML.Replace("@SUBTOTAL", pFactura.SubTotal.ToString("C2"));
            plantillaHTML = plantillaHTML.Replace("@MÉTODO", pFactura.MetodoPago.Nombre);
            plantillaHTML = plantillaHTML.Replace("@RECARGO", $"[{pFactura.MetodoPago.Nombre} + {pFactura.MetodoPago.Recargo.ToString("##'%'")}]");
            plantillaHTML = plantillaHTML.Replace("@DESCUENTO", $"[{pFactura.DescuentoAplicado.Nombre} - {pFactura.DescuentoAplicado.Porcentaje.ToString("##'%'")}]");
            plantillaHTML = plantillaHTML.Replace("@SEÑA", $"-{pFactura.Seña.Total.ToString("C2")}");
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

        private void txtBuscarPorNombre_TextChanged(object sender, EventArgs e)
        {

            try
            {
                string patron = txtBuscarPorNombre.Text.Trim();
                Regex reNombre = new Regex(patron, RegexOptions.IgnoreCase);


                RefrescarDGV(listaFacturas.Where(x => reNombre.IsMatch(x.Cliente.ToString()) || reNombre.IsMatch(x.Cliente.Numero)).ToList());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscarPorFactura_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string patron = txtBuscarPorFactura.Text.Trim();
                Regex reNumero = new Regex(patron);


                RefrescarDGV(listaFacturas.Where(x => reNumero.IsMatch(x.Numero.ToString())).ToList());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
