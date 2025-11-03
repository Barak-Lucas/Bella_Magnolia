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
    public partial class FrmModifMetodoPago : Form
    {
        MetodoPagoBE metodoModif;
        MetodoPagoBL blMetodo;
        public FrmModifMetodoPago(MetodoPagoBE pMetodoModif)
        {
           


            try
            {
                InitializeComponent();
                this.blMetodo = new MetodoPagoBL();
                this.metodoModif = pMetodoModif;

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
                bool porcentaje = Decimal.TryParse(txtPorcentaje.Text, out decimal pPorcentaje);
                if (!porcentaje || pPorcentaje < 0 || pPorcentaje > 100)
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

                metodoModif.Nombre = txtNombre.Text;
                metodoModif.Recargo = pPorcentaje;

                blMetodo.Modificar(metodoModif);


                MessageBox.Show("Modificación exitosa", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmModifMetodoPago_Load(object sender, EventArgs e)
        {

            try
            {
                txtNombre.Text = this.metodoModif.Nombre;
                txtPorcentaje.Text = this.metodoModif.Recargo.ToString();
                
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

        private void txtPorcentaje_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(e.KeyChar <= 57 && e.KeyChar >= 48) && (e.KeyChar != (char)Keys.Back))
            {
                if (e.KeyChar != 44)
                    e.KeyChar = (char)Keys.None;
            }
        }
    }
}
