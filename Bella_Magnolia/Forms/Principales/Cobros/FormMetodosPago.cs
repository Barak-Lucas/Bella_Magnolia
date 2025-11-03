using L1_GUI.Forms.Pop_Ups.Modificadores;
using L2_BE;
using L3_BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L1_GUI.Forms.Principales.Cobros
{
    public partial class FormMetodosPago : Form
    {
        List<MetodoPagoBE> listaMetodos;

        Form frmPadre;
        MetodoPagoBL blMetodoPago;
        public FormMetodosPago(Form pFrmPadre)
        {


            try
            {
                InitializeComponent();
                this.frmPadre = pFrmPadre;
                this.blMetodoPago = new MetodoPagoBL();
                this.listaMetodos = blMetodoPago.ConsultarMetodosPago();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormMetodosPago_Load(object sender, EventArgs e)
        {

            try
            {
                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;

                this.dgvMetodos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                this.dgvMetodos.MultiSelect = false;

                RefrescarDGV();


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
                this.dgvMetodos.DataSource = null;
                this.dgvMetodos.DataSource = blMetodoPago.ConsultarMetodosPago();
                this.dgvMetodos.Refresh();
                this.dgvMetodos.Columns["Recargo"].DefaultCellStyle.Format = "0.##'%'";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txtPorcentaje_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!(e.KeyChar <= 57 && e.KeyChar >= 48) && (e.KeyChar != (char)Keys.Back))
            {
                if (e.KeyChar != 44)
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

        private void FormMetodosPago_FormClosed(object sender, FormClosedEventArgs e)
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

        private void btnCrear_Click(object sender, EventArgs e)
        {
            try
            {
                bool porcentaje = Decimal.TryParse(txtPorcentaje.Text, out decimal pRecargo);
                if (!porcentaje || pRecargo < 0 || pRecargo > 100)
                {
                    MessageBox.Show("El valor ingresado como porcentaje de método de pago no es válido.\r" +
                                    "Los valores pueden ir desde 0,00% a 100,00%", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (string.IsNullOrEmpty(txtNombre.Text))
                {
                    MessageBox.Show("El valor ingresado como nombre de método de pago no es válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                MetodoPagoBE metodo = new MetodoPagoBE(txtNombre.Text, pRecargo);
                MetodoPagoBE metodoExistente = blMetodoPago.ConsultarMetodosPago().Find(d => d.Nombre.ToLower() == txtNombre.Text.ToLower());

                //Ya existe ese descuento y esta en uso 
                if (metodoExistente != null && metodoExistente.Activo)
                {
                    MessageBox.Show("Ya existe un método de pago con el mismo nombre.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }//ya existe pero esta dado de baja lógicamente
                else if (metodoExistente != null && !metodoExistente.Activo)
                {
                    metodoExistente.Activo = true;
                    metodoExistente.Recargo = pRecargo;
                    blMetodoPago.Modificar(metodoExistente);
                }
                else//darlo de alta desde 0 
                {
                    blMetodoPago.Alta(metodo);
                }

                RefrescarDGV();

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
                if (dgvMetodos.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Seleccione un método de pago para modificar", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvMetodos.SelectedRows[0].Cells["ID"].Value);

                MetodoPagoBE metodo = blMetodoPago.ConsultarMetodosPago().Find(d => d.ID == id);

                FrmModifMetodoPago frmMetodoModif = new FrmModifMetodoPago(metodo);
                frmMetodoModif.ShowDialog();
                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvMetodos.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Seleccione un método de pago para modificar", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvMetodos.SelectedRows[0].Cells["ID"].Value);

                MetodoPagoBE metodo = listaMetodos.Find(d => d.ID == id);


                DialogResult result = MessageBox.Show($"¿Eliminar método de pago {metodo.Nombre}?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result != DialogResult.OK)
                {
                    return;
                }

                blMetodoPago.Baja(metodo);

                MessageBox.Show("Método de pago eliminado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
