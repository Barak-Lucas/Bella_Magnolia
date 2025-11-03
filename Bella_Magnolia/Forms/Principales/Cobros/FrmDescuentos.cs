using L1_GUI.Forms.Pop_Ups.Modificadores;
using L2_BE;
using L3_BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L1_GUI.Forms.Pop_Ups.Cobros
{
    public partial class FrmDescuentos : Form
    {
        Form frmPrincipal;
        DescuentoBL blDescuento;
        List<DescuentoBE> listaDescuentos;
        public FrmDescuentos(Form pFrm)
        {
            


            try
            {
                InitializeComponent();
                this.frmPrincipal = pFrm;
                this.blDescuento = new DescuentoBL();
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
                listaDescuentos = blDescuento.ConsultarDescuentos();
                this.dgvDescuentos.DataSource = null;
                this.dgvDescuentos.DataSource = listaDescuentos.Where(d => d.Activo).ToList();
                ConfigurarComponentes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmDescuentos_Load(object sender, EventArgs e)
        {

            try
            {
                RefrescarDGV();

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
                this.dgvDescuentos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                this.dgvDescuentos.MultiSelect = false;
                this.dgvDescuentos.Columns["Porcentaje"].DefaultCellStyle.Format = $"0.##'%'";
                this.dgvDescuentos.Columns["ID"].Visible = false;
                this.dgvDescuentos.Columns["Activo"].Visible = false;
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
                e.KeyChar = (char)Keys.None;
            }

        }

        private void btnCrear_Click(object sender, EventArgs e)
        {

            try
            {
                bool porcentaje = Int32.TryParse(txtPorcentaje.Text, out int pPorcentaje);
                if (!porcentaje || pPorcentaje < 0 || pPorcentaje > 100)
                {
                    MessageBox.Show("El valor ingresado como porcentaje de descuento no es válido.\r" +
                                    "Los valores pueden ir desde 0% a 100%", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (string.IsNullOrEmpty(txtNombre.Text))
                {
                    MessageBox.Show("El valor ingresado como nombre de descuento no es válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                DescuentoBE descuento = new DescuentoBE(txtNombre.Text, pPorcentaje);
                DescuentoBE descuentoExistente = blDescuento.ConsultarDescuentos().Find(d => d.Nombre.ToLower() == txtNombre.Text.ToLower());

                //Ya existe ese descuento y esta en uso 
                if (descuentoExistente != null && descuentoExistente.Activo)
                {
                    MessageBox.Show("Ya existe un descuento con el mismo nombre.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }//ya existe pero esta dado de baja lógicamente
                else if (descuentoExistente != null && !descuentoExistente.Activo)
                {
                    descuentoExistente.Activo = true;
                    descuentoExistente.Porcentaje = pPorcentaje;
                    blDescuento.Modificar(descuentoExistente);
                }
                else//darlo de alta desde 0 
                {
                    blDescuento.Alta(descuento);
                }

                RefrescarDGV();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmDescuentos_FormClosed(object sender, FormClosedEventArgs e)
        {

            try
            {
                this.frmPrincipal.Show();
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
                if (dgvDescuentos.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Seleccione un descuento para modificar", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvDescuentos.SelectedRows[0].Cells["ID"].Value);

                DescuentoBE descuento = listaDescuentos.Find(d => d.ID == id);

                FrmDtoModif frmDtoModif = new FrmDtoModif(descuento);
                frmDtoModif.ShowDialog();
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
                if (dgvDescuentos.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Seleccione un descuento para modificar", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvDescuentos.SelectedRows[0].Cells["ID"].Value);

                DescuentoBE descuento = blDescuento.ConsultarDescuentos().Find(d => d.ID == id);


                DialogResult result = MessageBox.Show($"¿Eliminar descuento {descuento.Nombre}?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result != DialogResult.OK)
                {
                    return;
                }

                blDescuento.Baja(descuento);

                MessageBox.Show("Descuento eliminado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefrescarDGV();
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
