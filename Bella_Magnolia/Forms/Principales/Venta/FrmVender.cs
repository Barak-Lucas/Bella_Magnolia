using L1_GUI.Forms.Pop_Ups;
using L1_GUI.Forms.Pop_Ups.Cobros;
using L2_BE;
using L3_BL;
using Microsoft.VisualBasic;
using System.Globalization;
using System.Text.RegularExpressions;


namespace L1_GUI.Forms.Principales.Venta
{
    public partial class FrmVender : Form
    {
        Form frmPadre;
        ProductoBL blProducto;
        ClienteBE clienteVenta;
        UsuarioBE usuario;

        List<ProductoBE> listaProductos;
        List<ItemCarritoBE> carrito = new List<ItemCarritoBE>();

        public FrmVender(Form pFrmPadre, UsuarioBE usuarioLoggeado)
        {

            try
            {

                InitializeComponent();
                this.usuario = usuarioLoggeado;
                this.frmPadre = pFrmPadre;
                this.blProducto = new ProductoBL();
                this.listaProductos = blProducto.ConsultarProductos();
                txtCliente.Text = "Seleccione un cliente";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void FrmVender_Load(object sender, EventArgs e)
        {

            try
            {
                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;
                RefrescarDgvProductos(listaProductos);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void RefrescarDgvProductos(List<ProductoBE> pLista)
        {
            try
            {
                this.dgvProductos.DataSource = null;
                this.dgvProductos.DataSource = pLista;
                this.dgvProductos.Refresh();

                this.dgvProductos.Columns["ID"].Visible = false;
                this.dgvProductos.Columns["Activo"].Visible = false;
                this.dgvProductos.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarCarrito(List<ItemCarritoBE> pList)
        {

            try
            {
                this.dgvCarrito.DataSource = null;
                this.dgvCarrito.DataSource = pList;
                this.dgvCarrito.Refresh();

                this.dgvCarrito.Columns["PrecioUnitario"].HeaderText = "Precio unitario";
                this.dgvCarrito.Columns["PrecioUnitario"].DefaultCellStyle.Format = "C2";
                this.dgvCarrito.Columns["Precio"].DefaultCellStyle.Format = "C2";
                this.dgvCarrito.ClearSelection();
                this.dgvProductos.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscarProducto_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string patron = txtBuscarProducto.Text.Trim();
                Regex reNombre = new Regex(patron, RegexOptions.IgnoreCase);

                RefrescarDgvProductos(listaProductos.Where(x => reNombre.IsMatch(x.Nombre) || reNombre.IsMatch(x.Codigo)).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnAgregar_Click(object sender, EventArgs e)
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

                bool bAdicion = Int32.TryParse(Interaction.InputBox("Ingrese la cantidad que se va a añadir al carrito de compras", "Añadir al carrito", "0"), out int pAdicion);

                if (!bAdicion || pAdicion < 1)
                {

                    MessageBox.Show("El valor ingresado para añadir al carrito no es válido. Verifique", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if(productoMas.Existencias < pAdicion)
                {
                    MessageBox.Show($"El producto tiene menor stock ({productoMas.Existencias}) del que intenta vender ({pAdicion}). Verifique", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                DialogResult result = MessageBox.Show($"¿Añadir [{pAdicion}] unidades de [{productoMas.Nombre}] al carrito de compras ?\r", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result != DialogResult.OK)
                {

                    MessageBox.Show("Adición cancelada", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                ItemCarritoBE itemExiste = carrito.Find(x => x.Producto.Codigo == productoMas.Codigo);

                if (itemExiste != null)
                {
                    itemExiste.Cantidad += pAdicion;
                }
                else
                {
                    productoMas.Existencias -= pAdicion;
                    carrito.Add(new ItemCarritoBE(productoMas, pAdicion));
                }

                ActualizarLabelSub();
                RefrescarCarrito(carrito);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarLabelSub()
        {

            try
            {
                decimal subtotal = 0m;
                foreach (ItemCarritoBE item in carrito)
                {
                    subtotal += item.Precio;
                }

                txtSub.Text = subtotal.ToString("C2");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvCarrito.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar un producto", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                string codigo = Convert.ToString(dgvCarrito.SelectedRows[0].Cells["Codigo"].Value);

                ItemCarritoBE itemMenos = carrito.Find(x => x.Producto.Codigo == codigo);

                if (itemMenos == null)
                {

                    MessageBox.Show("El producto está en el carrito pero no se encuentra en la lista. Contacte con el administrador", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                bool bDecremento = Int32.TryParse(Interaction.InputBox("Ingrese la cantidad que se va a quitar del carrito", "Quitar al carrito", $"{itemMenos.Cantidad}"), out int pDecremento);

                if (!bDecremento || pDecremento < 1)
                {

                    MessageBox.Show("El valor ingresado para quitar al carrito no es válido. Verifique", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (itemMenos.Cantidad < pDecremento)
                {
                    MessageBox.Show($"El valor ingresado para quitar al carrito ({pDecremento}) es más grande que la cantidad actual del producto ({itemMenos.Cantidad}). Verifique", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                DialogResult result = MessageBox.Show($"¿Quitar [{pDecremento}] unidades de [{itemMenos.Producto}] al carrito?\r", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result != DialogResult.OK)
                {

                    MessageBox.Show("Decremento cancelado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (pDecremento == itemMenos.Cantidad)
                    carrito.Remove(itemMenos);
                else
                    itemMenos.Cantidad -= pDecremento;

                RefrescarCarrito(carrito);
                ActualizarLabelSub();

                MessageBox.Show("¡Se ha actualizado el carrito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmVender_FormClosed(object sender, FormClosedEventArgs e)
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

        private void btnCliente_Click(object sender, EventArgs e)
        {

            try
            {
                FrmBuscarCliente frmBuscar = new FrmBuscarCliente(this);
                frmBuscar.ShowDialog();

                this.clienteVenta = frmBuscar.clienteSeleccionado;

                if (clienteVenta != null)
                {
                    txtCliente.Text = clienteVenta.ToString();
                }
                else
                {
                    txtCliente.Text = "Seleccione un cliente";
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

        private void btnTotalizar_Click(object sender, EventArgs e)
        {

            try
            {
                if (clienteVenta == null || String.IsNullOrEmpty(txtCliente.Text))
                {

                    DialogResult result = MessageBox.Show("Está a punto de generar una factura sin un cliente registrado.\r\n ¿Continuar?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if(result != DialogResult.OK)
                    {

                        MessageBox.Show("Se ha cancelado la totalización", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                }
                if(carrito.Count < 1)
                {
                    MessageBox.Show("¡El carrito está vacío!", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                FrmCobrarVenta frmCobrar = new FrmCobrarVenta(carrito, clienteVenta, usuario);
                frmCobrar.ShowDialog();

                if (frmCobrar.CobroEfectuado)
                {
                    foreach (ItemCarritoBE item in carrito)
                    {
                        blProducto.DecrementarExistencias(item.Producto, item.Cantidad);
                    }
                    MessageBox.Show("Cobro efectuado", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarVenta(); 
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarVenta()
        {

            try
            {
                carrito.Clear();
                RefrescarCarrito(carrito);
                txtCliente.Text = "Seleccione un cliente";
                txtSub.Text = string.Empty;
                clienteVenta = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
