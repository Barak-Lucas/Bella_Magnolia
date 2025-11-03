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

namespace L1_GUI.Forms.Pop_Ups.Modificadores
{
    public partial class FrmDtoModif : Form
    {
        DescuentoBE descuentoModif;
        DescuentoBL blDescuento;
        public FrmDtoModif(DescuentoBE pDescuento)
        {
           

            try
            {
                InitializeComponent();
                this.descuentoModif = pDescuento;
                this.blDescuento = new DescuentoBL();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmDtoModif_Load(object sender, EventArgs e)
        {

            try
            {
                txtNombre.Text = this.descuentoModif.Nombre;
                txtPorcentaje.Text = this.descuentoModif.Porcentaje.ToString();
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

                descuentoModif.Nombre = txtNombre.Text;
                descuentoModif.Porcentaje = pPorcentaje;

                blDescuento.Modificar(descuentoModif);


                MessageBox.Show("Modificación exitosa", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmDtoModif_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPorcentaje_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(e.KeyChar <= 57 && e.KeyChar >= 48) && (e.KeyChar != (char)Keys.Back))
            {
                 e.KeyChar = (char)Keys.None;
            }
        }
    }
}
