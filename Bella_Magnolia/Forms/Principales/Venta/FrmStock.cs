using L1_GUI.Forms.Pop_Ups.Modificadores;
using L1_GUI.Forms.Principales.Venta;
using L2_BE;
using L3_BL;
using Microsoft.VisualBasic;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace L1_GUI.Forms.Principales
{
    public partial class FrmStock : Form
    {
        Form frmPadre;
        ProductoBL blProducto;
        List<ProductoBE> listaProductos;


        public FrmStock(Form pFrmPadre)
        {

            try
            {
                InitializeComponent();
                this.frmPadre = pFrmPadre;
                this.blProducto = new ProductoBL();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void FrmStock_Load(object sender, EventArgs e)
        {

            try
            {
                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;

                this.listaProductos = blProducto.ConsultarProductos();
                this.cmbCategoria.DataSource = blProducto.ConsultarCategorias();
                RefrescarDGV(listaProductos);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void RefrescarDGV(List<ProductoBE> pLista)
        {

            try
            {
                this.listaProductos = pLista;
                this.dgvProductos.DataSource = null;
                this.dgvProductos.DataSource = pLista;
                this.dgvProductos.Refresh();

                ConfigurarVistaDGV();
                this.dgvProductos.ClearSelection();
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
                this.dgvProductos.Columns["ID"].Visible = false;
                this.dgvProductos.Columns["Activo"].Visible = false;
                this.dgvProductos.Columns["Precio"].DefaultCellStyle.Format = "C2";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDarDeAlta_Click(object sender, EventArgs e)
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

                    DialogResult result = MessageBox.Show("¿Dar de alta el producto sin una descripción?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                    if (result != DialogResult.OK)
                    {

                        MessageBox.Show("Operación cancelada", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                }

                ProductoBE producto = new ProductoBE(codigo, nombre, descripcion, pPrecio, cat);

                if (listaProductos.Any(x => x.Codigo == codigo))
                {

                    MessageBox.Show("El código ingresado ya se encuentra asociado a otro producto. Verifique", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                blProducto.AltaProducto(producto);


                MessageBox.Show("¡Alta del producto exitosa!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefrescarDGV(blProducto.ConsultarProductos());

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

        private void btnMas_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvProductos.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar un producto", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvProductos.SelectedRows[0].Cells["ID"].Value);

                ProductoBE productoMas = listaProductos.Find(x => x.ID == id);

                if (productoMas == null)
                {

                    MessageBox.Show("El producto está en la grilla pero no se encuentra en la lista. Contacte con el administrador", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                bool bAdicion = Int32.TryParse(Interaction.InputBox("Ingrese la cantidad que se va a añadir al stock del producto", "Añadir al stock", "0"), out int pAdicion);

                if (!bAdicion || pAdicion < 1)
                {

                    MessageBox.Show("El valor ingresado para añadir al stock no es válido. Verifique", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }


                DialogResult result = MessageBox.Show($"¿Añadir [{pAdicion}] unidades al stock de [{productoMas.Nombre}]?\r", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result != DialogResult.OK)
                {

                    MessageBox.Show("Adición cancelada", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                blProducto.IncrementarExistencias(productoMas, pAdicion);


                MessageBox.Show("¡Se ha actualizado el stock!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefrescarDGV(blProducto.ConsultarProductos());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMenos_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProductos.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar un producto", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvProductos.SelectedRows[0].Cells["ID"].Value);

                ProductoBE productoMenos = listaProductos.Find(x => x.ID == id);

                if (productoMenos == null)
                {

                    MessageBox.Show("El producto está en la grilla pero no se encuentra en la lista. Contacte con el administrador", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                bool bAdicion = Int32.TryParse(Interaction.InputBox("Ingrese la cantidad que se va a decrementar al stock del producto", "Añadir al stock", "0"), out int pDecremento);

                if (!bAdicion || pDecremento < 1)
                {

                    MessageBox.Show("El valor ingresado para quitar al stock no es válido. Verifique", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (productoMenos.Existencias < pDecremento)
                {
                    MessageBox.Show($"El valor ingresado para quitar al stock ({pDecremento}) es más grande que el stock actual del producto ({productoMenos.Existencias}). Verifique", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                DialogResult result = MessageBox.Show($"¿Decrementar [{pDecremento}] unidades al stock de [{productoMenos.Nombre}]?\r", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result != DialogResult.OK)
                {

                    MessageBox.Show("Decremento cancelado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }


                blProducto.DecrementarExistencias(productoMenos, pDecremento);


                MessageBox.Show("¡Se ha actualizado el stock!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefrescarDGV(blProducto.ConsultarProductos());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvProductos.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar un producto", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvProductos.SelectedRows[0].Cells["ID"].Value);

                ProductoBE productoBaja = listaProductos.Find(x => x.ID == id);

                if (productoBaja == null)
                {

                    MessageBox.Show("El producto está en la grilla pero no se encuentra en la lista. Contacte con el administrador", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }


                DialogResult result = MessageBox.Show($"¿Desea dar de baja el producto [{productoBaja.Nombre}] con código [{productoBaja.Codigo}]?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result != DialogResult.OK)
                {

                    MessageBox.Show("Operación cancelada", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }


                MessageBox.Show("Producto dado de baja", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                blProducto.BajaProducto(productoBaja);
                RefrescarDGV(blProducto.ConsultarProductos());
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
                if (dgvProductos.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar un producto", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvProductos.SelectedRows[0].Cells["ID"].Value);

                ProductoBE productoModif = listaProductos.Find(x => x.ID == id);

                if (productoModif == null)
                {
                    MessageBox.Show("El producto está en la grilla pero no se encuentra en la lista. Contacte con el administrador", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }


                FrmModifProducto frmModif = new FrmModifProducto(productoModif);
                frmModif.ShowDialog();

                RefrescarDGV(blProducto.ConsultarProductos());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbCategoria_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                RefrescarDGV(listaProductos.OrderBy(x => x.Categoria.Nombre).ToList());
                ConfigurarVistaDGV();
                this.dgvProductos.Columns["Categoria"].DisplayIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbExistencias_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                RefrescarDGV(listaProductos.OrderBy(x => x.Existencias).ToList());
                ConfigurarVistaDGV();
                this.dgvProductos.Columns["Existencias"].DisplayIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbPrecio_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                RefrescarDGV(listaProductos.OrderBy(x => x.Precio).ToList());
                ConfigurarVistaDGV();
                this.dgvProductos.Columns["Precio"].DisplayIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

            try
            {
                string patron = txtBuscar.Text.Trim();
                Regex reNombre = new Regex(patron, RegexOptions.IgnoreCase);


                RefrescarDGV(listaProductos.Where(x => reNombre.IsMatch(x.Nombre) || reNombre.IsMatch(x.Codigo)).ToList());
                ConfigurarVistaDGV();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbExistDES_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                try
                {
                    RefrescarDGV(listaProductos.OrderByDescending(x => x.Existencias).ToList());
                    ConfigurarVistaDGV();
                    this.dgvProductos.Columns["Existencias"].DisplayIndex = 1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmStock_FormClosed(object sender, FormClosedEventArgs e)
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

        private void btnNuevaCategoria_Click(object sender, EventArgs e)
        {

            try
            {
                FrmCategorias frmCats = new FrmCategorias();
                frmCats.ShowDialog();

                cmbCategoria.DataSource = blProducto.ConsultarCategorias();
                RefrescarDGV(blProducto.ConsultarProductos());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
