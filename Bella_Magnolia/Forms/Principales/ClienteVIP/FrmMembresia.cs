using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using L1_GUI.Forms.Pop_Ups;
using L1_GUI.Properties;
using L2_BE;
using L3_BL;
using Microsoft.VisualBasic;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;


namespace L1_GUI.Forms.Principales.ClienteVIP
{
    public partial class FrmMembresia : Form
    {
        Form frmpadre;
        MembresiaBL blMembresia;
        ClienteBE clienteSeleccionado;
        List<MembresiaBE> listaMembresias;
        FacturaBL blFactura;
        ComboBL blCombo;
        decimal valor;

        public FrmMembresia(Form pFrmPadre)
        {

            try
            {
                InitializeComponent();
                this.frmpadre = pFrmPadre;
                this.blMembresia = new MembresiaBL();
                this.blFactura = new FacturaBL();
                this.blCombo = new ComboBL();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmMembresia_Load(object sender, EventArgs e)
        {

            try
            {
                MessageBox.Show("RENOVAR APARECE MEMBRESIA DOS VECES");
                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;

                listaMembresias = blMembresia.ConsultarMembresias();
                RefrescarDGV(listaMembresias);
                ConfigurarComponentes();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarDGV(List<MembresiaBE> pLista)
        {

            try
            {
                this.dgvMembresia.DataSource = null;
                this.dgvMembresia.DataSource = pLista;
                this.dgvMembresia.Refresh();
                this.dgvMembresia.ClearSelection();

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
                this.dgvMembresia.Columns["ID"].Visible = false;
                this.dgvMembresia.Columns["Vencimiento"].Width = 200;
                this.dgvMembresia.Columns["Cliente"].Width = 200;
                this.dgvMembresia.Columns["Vencimiento"].DefaultCellStyle.Format = "dd 'de' MMM 'del' yyyy";

                foreach (DataGridViewRow row in this.dgvMembresia.Rows)
                {
                    DateTime vencimiento = Convert.ToDateTime(row.Cells["Vencimiento"].Value.ToString());
                    TimeSpan diferencia = vencimiento - DateTime.Now;
                    int diasRestantes = diferencia.Days;

                    if (diasRestantes < 0)
                        row.DefaultCellStyle.BackColor = Color.Salmon;
                    else
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                }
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
                this.dgvMembresia.MultiSelect = false;
                this.dgvMembresia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                valor = blMembresia.ConsultarValor();
                txtValor.Text = valor.ToString("C2");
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
                string input = Interaction.InputBox("Ingrese el valor que tendrá la membresía de ahora en adelante:", "Nuevo valor de membresía", txtValor.Text);

                if (string.IsNullOrEmpty(input)) return;

                decimal valorViejo = Convert.ToDecimal(txtValor.Text.Replace("$", ""));
                Boolean bValor = Decimal.TryParse(input.Replace("$", ""), out decimal pValor);

                if (!bValor)
                {
                    MessageBox.Show("El valor ingresado como valor de la membresía no es válido", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }


                DialogResult result = MessageBox.Show($"¿Modificar el valor de la membresía de [{valorViejo.ToString("C2")}] a [{pValor.ToString("C2")}]?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result != DialogResult.OK)
                {

                    MessageBox.Show("Cancelado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                blMembresia.ModificarPrecio(pValor);

                MessageBox.Show("Modificación exitosa", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmMembresia_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.frmpadre.Show();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {

            try
            {

                FrmBuscarCliente frmBuscar = new FrmBuscarCliente(this);
                frmBuscar.ShowDialog();

                clienteSeleccionado = frmBuscar.clienteSeleccionado;

                if (clienteSeleccionado == null)
                {
                    LimpiarCampos();
                    return;
                }
                else if (listaMembresias.Any(m => m.Cliente.ID == clienteSeleccionado.ID))
                {

                    MessageBox.Show("El cliente seleccionado ya tiene una membresía. Renuévela desde la grilla de membresías.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    LimpiarCampos();
                    return;
                }

                this.txtNumeroCliente.Text = clienteSeleccionado.Numero;
                this.txtNombreCliente.Text = $"{clienteSeleccionado.Nombre} {clienteSeleccionado.Apellido}";
                lblVencimiento.Text = DateTime.Now.AddDays(30).ToString("dd 'de' MMMM 'del' yyyy");


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            this.txtNumeroCliente.Text = string.Empty;
            this.txtNombreCliente.Text = string.Empty;
            this.lblVencimiento.Text = string.Empty;
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {

            try
            {

                bool bValor = Decimal.TryParse(txtValor.Text.Replace("$", ""), out decimal pValor);

                if (String.IsNullOrEmpty(txtNumeroCliente.Text) || String.IsNullOrEmpty(txtNombreCliente.Text) || clienteSeleccionado == null)
                {

                    MessageBox.Show("Debe seleccionar un cliente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (String.IsNullOrEmpty(txtValor.Text) || !bValor || pValor < 0)
                {
                    MessageBox.Show("El valor de la membresía no se encuentra dentro del rango admitido", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }


                DialogResult result = MessageBox.Show($"¿Dar de alta al cliente [{clienteSeleccionado}]\r con una membresía por {txtValor.Text}?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result != DialogResult.OK)
                {
                    MessageBox.Show("Cancelado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                MembresiaBE membresia = new MembresiaBE(clienteSeleccionado);

                FrmCobrarMembresia frmCobrar = new FrmCobrarMembresia(membresia, pValor, true);
                frmCobrar.ShowDialog();

                if (frmCobrar.CobroEfectuado)
                {                   

                    LimpiarCampos();
                    RefrescarDGV(blMembresia.ConsultarMembresias());

                    //RESET CONSUMOS DEL COMBO AL HABER PAGADO MEMBRESÍA

                    ResetearCombo(membresia);

                    MessageBox.Show($"¡Membresía creada. Ahora el cliente {clienteSeleccionado} es V.I.P.!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("El usuario canceló el cobro de la membresía", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetearCombo(MembresiaBE membresia)
        {
            ComboBE combo = blCombo.BuscarComboCliente(membresia.Cliente.ID);

            if (combo != null)
            {
                blCombo.ResetConsumos(membresia, combo);
            }
        }

        private void btnExtender_Click(object sender, EventArgs e)
        {

            try
            {
                bool bValor = Decimal.TryParse(txtValor.Text.Replace("$", ""), out decimal pValor);

                if (String.IsNullOrEmpty(txtValor.Text) || !bValor || pValor < 0)
                {
                    MessageBox.Show("El valor de la membresía no se encuentra dentro del rango admitido", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (dgvMembresia.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar una membresía", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }


                int id = Convert.ToInt32(dgvMembresia.SelectedRows[0].Cells["ID"].Value);

                MembresiaBE membresia = blMembresia.ConsultarMembresias().Find(x => x.ID == id);

                if (membresia is null)
                {
                    MessageBox.Show("La membresía de la grilla no se encuentra en la lista. Contacte con el administrador", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                DialogResult result1 = DialogResult.Cancel;

                if (membresia.Vencida)
                {

                    result1 = MessageBox.Show("La membresía será reactivada con vencimiento el día:\r" +
                                                            $"{DateTime.Now.AddDays(30).ToString("dd 'de' MMMM 'del' yyyy")}\r" +
                                                            $"¿Confirma la operación?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                }
                else
                {
                    result1 = MessageBox.Show("La membresía tendrá el vencimiento desplazado hacia el día:\r" +
                                                            $"{membresia.Vencimiento.AddDays(30).ToString("dd 'de' MMMM 'del' yyyy")}\r" +
                                                            $"¿Confirma la operación?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                }

                if (result1 != DialogResult.OK)
                {

                    MessageBox.Show("Cancelado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                FrmCobrarMembresia frmCobrar = new FrmCobrarMembresia(membresia, pValor, false);
                frmCobrar.ShowDialog();

                if (frmCobrar.CobroEfectuado)
                {
                    LimpiarCampos();

                    blMembresia.Renovar(membresia);
                    RefrescarDGV(blMembresia.ConsultarMembresias());

                    ResetearCombo(membresia);

                    MessageBox.Show("Membresía extendida. Consumos del combo reseteados", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("El usuario canceló el cobro de la membresía", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

               

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnRevocar_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvMembresia.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar una membresía", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }


                int id = Convert.ToInt32(dgvMembresia.SelectedRows[0].Cells["ID"].Value);

                MembresiaBE membresia = listaMembresias.Find(x => x.ID == id);

                if (membresia.Vencida)
                {
                    MessageBox.Show("La membresía se encuentra vencida", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }


                if (membresia is null)
                {
                    MessageBox.Show("La membresía de la grilla no se encuentra en la lista. Contacte con el administrador", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }


                DialogResult result = MessageBox.Show($"La membresía [{membresia.Numero}] que vence el [{membresia.Vencimiento.ToString("dd/MM/yyyy")}] de [{membresia.Cliente}] figurará como \"Vencida\".\r" +
                                                      $"El cliente dejará de ser V.I.P y perderá acceso a cualquier combo que tuviera hasta que se renueve la membresía.\r" +
                                                      "¿Está completamente segura de la acción a realizar?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result != DialogResult.OK)
                {

                    MessageBox.Show("Cancelado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                blMembresia.Finalizar(membresia);
                RefrescarDGV(listaMembresias);

                MessageBox.Show("Cliente ya no es V.I.P.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

      
        private void txtBuscarPorNombre_TextChanged(object sender, EventArgs e)
        {

            try
            {
                string patron = txtBuscarPorNombre.Text.Trim();
                Regex reNombre = new Regex(patron, RegexOptions.IgnoreCase);


                RefrescarDGV(listaMembresias.Where(m => reNombre.IsMatch(m.Cliente.ToString()) ||
                                                        reNombre.IsMatch(m.Cliente.Numero) &&
                                                        m.Cliente.Activo).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbASC_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                RefrescarDGV(listaMembresias.OrderBy(m => m.Vencimiento).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbDES_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                RefrescarDGV(listaMembresias.OrderByDescending(m => m.Vencimiento).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click_1(object sender, EventArgs e)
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
