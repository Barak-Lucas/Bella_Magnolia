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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L1_GUI.Forms.Pop_Ups.Cobros
{
    public partial class FrmHistorialSeñas : Form
    {
        FacturaBL blFactura;
        ClienteBL blCliente;
        List<FacturaSeñaBE> listaFacturas;

        Form frmPadre;
        CultureInfo cultura;

        public FrmHistorialSeñas(Form pFrmPadre)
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

        private void FrmHistorialSeñas_Load(object sender, EventArgs e)
        {

            try
            {
                this.listaFacturas = blFactura.ConsultarFacturasSeñas();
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

        private void RefrescarDGV(List<FacturaSeñaBE> pLista)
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
                this.dgvFacturas.Columns["Total"].DefaultCellStyle.FormatProvider = cultura;
                this.dgvFacturas.Columns["Total"].DefaultCellStyle.Format = "C2";
                this.dgvFacturas.Columns["Fecha"].Width = 150;
                this.dgvFacturas.Columns["Fecha"].HeaderText = "Fecha y Hora";

                foreach (DataGridViewRow row in dgvFacturas.Rows)
                {
                    row.DefaultCellStyle.BackColor = Color.LightBlue;
                }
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

        private void btnImprimir_Click(object sender, EventArgs e)
        {

            try
            {
                if (this.dgvFacturas.SelectedRows.Count < 1)
                {

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmHistorialSeñas_FormClosed(object sender, FormClosedEventArgs e)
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

        private void btnReimprimir_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvFacturas.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar una factura para reimprimir", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvFacturas.SelectedRows[0].Cells["ID"].Value);
                FacturaSeñaBE factura = listaFacturas.Find(x => x.ID == id);

                if (factura is null)
                {
                    MessageBox.Show("La factura de la grilla no se encontró en la lista. Contacte al adminsitrador", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                ImprimirFacturaSeña(factura);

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

        public void ImprimirFacturaSeña(FacturaSeñaBE pFactura)
        {

            SaveFileDialog guardarDialog = new SaveFileDialog();
            guardarDialog.FileName = $"Factura N° [{pFactura.Numero}] [SEÑA] -  [{pFactura.Cliente.ToString()}].pdf";

            string plantillaHTML = Resources.FACTURA_BM_SEÑA_V1.ToString();
            plantillaHTML = plantillaHTML.Replace("@NUMEROFACTURA", pFactura.Numero);
            plantillaHTML = plantillaHTML.Replace("@CLIENTE", pFactura.Cliente.ToString());
            plantillaHTML = plantillaHTML.Replace("@FECHA", pFactura.Fecha.ToString("dd/MM/yyyy    HH:mm:ss"));
            plantillaHTML = plantillaHTML.Replace("@DETALLES", $"[REIMPRESIÓN {DateTime.Now}] " + pFactura.Concepto);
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
