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

namespace L1_GUI.Forms.Pop_Ups.Modificadores
{
    public partial class FrmModifProducto : Form
    {
        ProductoBE productoModif;
        ProductoBL blProducto;
        public FrmModifProducto(ProductoBE pProducto)
        {

            try
            {
                this.productoModif = pProducto;
                this.blProducto = new ProductoBL();
                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }



        private void FrmModifProducto_Load(object sender, EventArgs e)
        {

            try
            {
                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;

                if (productoModif == null)
                {
                    MessageBox.Show("Pasó algo malo. Contacte con el administrador :( ", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    this.Close();
                }

                txtCodigo.Text = productoModif.Codigo;
                txtPrecio.Text = productoModif.Precio.ToString("N0");
                txtNombre.Text = productoModif.Nombre;
                txtDesc.Text = productoModif.Descripcion;

                cmbCategoria.DataSource = blProducto.ConsultarCategorias();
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
                string nombre = txtNombre.Text;
                string codigo = txtCodigo.Text;
                string descripcion = txtDesc.Text;
                CategoriaBE cat = (CategoriaBE)cmbCategoria.SelectedValue;

                bool bPrecio = Decimal.TryParse(txtPrecio.Text, out decimal pPrecio);
                if (!bPrecio || pPrecio < 1)
                {
                    MessageBox.Show("Verifique el precio ingresado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (String.IsNullOrEmpty(nombre))
                {
                    MessageBox.Show("Verifique que el nombre ingresado sea válido", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (String.IsNullOrEmpty(codigo))
                {
                    MessageBox.Show("Verifique que el código ingresado sea válido", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (cat == null)
                {
                    MessageBox.Show("Verifique la categoría ingresada. Si no hay categorías disponibles, cree una primero", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (String.IsNullOrEmpty(descripcion))
                {

                    DialogResult result = MessageBox.Show("¿Dejar el producto sin una descripción?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                    if (result != DialogResult.OK)
                    {

                        MessageBox.Show("Operación cancelada", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                }




                DialogResult result2 = MessageBox.Show($"Confirme los cambios realizados:\r" +
                                                       $"Codigo: [{productoModif.Codigo}] ➡ [{codigo}]\r" +
                                                       $"Nombre: [{productoModif.Nombre}] ➡ [{nombre}]\r" +
                                                       $"Descripción: [{productoModif.Descripcion}] ➡ [{descripcion}]\r" +
                                                       $"Categoría: [{productoModif.Categoria}] ➡ [{cat.ToString()}]\r" +
                                                       $"Precio: [{productoModif.Precio.ToString("C2")}] ➡ [{pPrecio.ToString("C2")}]", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if(result2 != DialogResult.OK)
                {

                    MessageBox.Show("Operación cancelada", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                ProductoBE producto = new ProductoBE(codigo, nombre, descripcion, pPrecio, cat);
                producto.ID = productoModif.ID;

                if (blProducto.ConsultarProductos().Any(x => x.Codigo == codigo && x.ID != productoModif.ID))
                {
                    MessageBox.Show("El código ingresado ya se encuentra asociado a otro producto. Verifique", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                blProducto.ModificarProducto(producto);

                
                MessageBox.Show("¡Producto modificado!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(e.KeyChar <= 57 && e.KeyChar >= 48) && (e.KeyChar != (char)Keys.Back))
            {
                e.KeyChar = (char)Keys.None;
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

        private void btnCancelar_Click(object sender, EventArgs e)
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
