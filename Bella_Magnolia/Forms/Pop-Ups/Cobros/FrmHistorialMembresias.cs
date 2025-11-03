using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using L1_GUI.Properties;
using L2_BE;
using L3_BL;
using System.Diagnostics;
using System.Text.RegularExpressions;


namespace L1_GUI.Forms.Pop_Ups.Cobros
{
    public partial class FrmHistorialMembresias : Form
    {
        Form frmPadre;
        FacturaBL blFactura;
        List<FacturaMembresiaBE> listaFacturas;
        public FrmHistorialMembresias(Form pFrmPadre)
        {


            try
            {
                InitializeComponent();
                this.frmPadre = pFrmPadre;
                this.blFactura = new FacturaBL();
                this.dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                this.dgvFacturas.MultiSelect = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void FrmHistorialMembresias_FormClosed(object sender, FormClosedEventArgs e)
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

        private void FrmHistorialMembresias_Load(object sender, EventArgs e)
        {

            try
            {
                this.listaFacturas = blFactura.ConsultarFacturasMembresias();
                RefrescarDGV(listaFacturas);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void RefrescarDGV(List<FacturaMembresiaBE> pLista)
        {

            try
            {           
                this.dgvFacturas.DataSource = null;
                this.dgvFacturas.DataSource = pLista;
                this.dgvFacturas.Refresh();

                foreach (DataGridViewRow row in dgvFacturas.Rows)
                {
                    row.DefaultCellStyle.BackColor = Color.PaleGoldenrod;
                }
                ConfigurarVistaDGV();
                this.dgvFacturas.ClearSelection();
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
                this.dgvFacturas.Columns["Total"].DefaultCellStyle.Format = "C2";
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
                FacturaMembresiaBE factura = listaFacturas.Find(x => x.ID == id);

                if (factura is null)
                {
                    MessageBox.Show("La factura de la grilla no se encontró en la lista. Contacte al adminsitrador", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                ImprimirFacturaMembresia(factura);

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

        public void ImprimirFacturaMembresia(FacturaMembresiaBE pFactura)
        {

            SaveFileDialog guardarDialog = new SaveFileDialog();
            guardarDialog.FileName = $"Factura N° [{pFactura.Numero}] [MEMBRESÍA] - [{pFactura.Cliente.ToString()}] - [REIMPRESA].pdf";

            string plantillaHTML = Resources.FACTURA_BM_MEMBRESIA_V2.ToString();
            plantillaHTML = plantillaHTML.Replace("@NUMEROFACTURA", pFactura.Numero);
            plantillaHTML = plantillaHTML.Replace("@CLIENTE", pFactura.Cliente.ToString());
            plantillaHTML = plantillaHTML.Replace("@MEMB", pFactura.Membresia.Numero.ToString());
            plantillaHTML = plantillaHTML.Replace("@VALIDA", pFactura.Fecha.ToString("dd/MM/yyyy"));
            plantillaHTML = plantillaHTML.Replace("@VENCE", pFactura.Membresia.Vencimiento.ToString("dd/MM/yyyy"));
            plantillaHTML = plantillaHTML.Replace("@DETALLES", pFactura.Concepto);
            plantillaHTML = plantillaHTML.Replace("@SUBTOTAL", pFactura.SubTotal.ToString("C2"));
            plantillaHTML = plantillaHTML.Replace("@MÉTODO", pFactura.MetodoPago.Nombre);
            plantillaHTML = plantillaHTML.Replace("@RECARGO", $"[{pFactura.MetodoPago.Nombre} + {pFactura.MetodoPago.Recargo.ToString("##'%'")}] ");
            plantillaHTML = plantillaHTML.Replace("@DESCUENTO", $"[{pFactura.DescuentoAplicado.Nombre} - {pFactura.DescuentoAplicado.Porcentaje.ToString("##'%'")}]");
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
