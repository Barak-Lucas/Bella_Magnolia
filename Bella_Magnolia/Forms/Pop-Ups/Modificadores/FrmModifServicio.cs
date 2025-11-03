using L1_GUI.Forms.Principales;
using L2_BE;
using L3_BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L1_GUI.Forms.Pop_Ups
{
    public partial class FrmModifServicio : Form
    {
        public ServicioBE servicioModif;
        ServicioBL blServicio;
        Action refreshDataGridPadre;
        public FrmModifServicio(ServicioBE pServicioModif, Action pRefresh)
        {
           

            try
            {
                InitializeComponent();
                this.servicioModif = pServicioModif;
                this.refreshDataGridPadre = pRefresh;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void FrmModifServicio_Load(object sender, EventArgs e)
        {

            try
            {
                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;

                this.blServicio = new ServicioBL();

                txtNombre.Text = servicioModif.Nombre;
                txtPrecio.Text = servicioModif.Precio.ToString("N0");
                txtDescr.Text = servicioModif.Descripcion;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bntModificar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text;
                bool parseOK = Decimal.TryParse(txtPrecio.Text, out decimal precioParseado);
                string descr = txtDescr.Text;


                if (!parseOK)
                {
                    MessageBox.Show("El precio ingresado no es válido. Verifique", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (string.IsNullOrEmpty(nombre))
                {
                    MessageBox.Show("El nombre ingresado no es válido. Verifique", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                DialogResult result2 = MessageBox.Show($"Confirme los cambios realizados:\r" +
                                                      $"Nombre: [{servicioModif.Nombre}] ➡ [{nombre}]\r" +
                                                      $"Precio: [{servicioModif.Precio}] ➡ [{precioParseado.ToString("N0")}]\r" +
                                                      $"Descripción: [{servicioModif.Descripcion}] ➡ [{descr}]\r",
                                                      "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result2 != DialogResult.OK)
                {
                    MessageBox.Show("Modificación cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                ServicioBE nuevosDatos = new ServicioBE(nombre, precioParseado, descr);
                nuevosDatos.Numero = servicioModif.Numero;
                nuevosDatos.ID = servicioModif.ID;

                blServicio.Modificar(nuevosDatos);
                refreshDataGridPadre();

                MessageBox.Show("Modificación exitosa", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtPrecio_Leave(object sender, EventArgs e)
        {

            try
            {
                bool parseOk = Decimal.TryParse(txtPrecio.Text, out Decimal precioOk);
                if (parseOk)
                {
                    txtPrecio.Text = precioOk.ToString("N0");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtPrecio_Enter(object sender, EventArgs e)
        {
            try
            {
                bool parseOk = Decimal.TryParse(txtPrecio.Text, out Decimal precioOk);
                if (parseOk)
                {
                    txtPrecio.Text = precioOk.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {

            try
            {
                MessageBox.Show("Test");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
