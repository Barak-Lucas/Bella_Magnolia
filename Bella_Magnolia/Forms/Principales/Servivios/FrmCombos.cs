using L1_GUI.Forms.Pop_Ups.Modificadores;
using L2_BE;
using L3_BL;
using Microsoft.VisualBasic;
using System.Globalization;


namespace L1_GUI.Forms.Principales.Servivios
{
    public partial class FrmCombos : Form
    {
        List<ServicioBE> listaServicios;
        List<ComboBE> listaCombos;
        List<ServicioBE> listaServiciosSeleccionados;

        Form formPadre;
        ServicioBL blServicio;
        ComboBL blCombo;


        public FrmCombos(Form pForm)
        {


            try
            {
                InitializeComponent();
                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;

                this.formPadre = pForm;
                this.blServicio = new ServicioBL();
                this.blCombo = new ComboBL();
                this.listaServiciosSeleccionados = new List<ServicioBE>();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmCombos_Load(object sender, EventArgs e)
        {

            try
            {
                this.dgvServicios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                this.dgvCombos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                this.dgvCombos.MultiSelect = false;
                this.dgvServicios.MultiSelect = true;

                listaServicios = blServicio.ConsultarServicios();
                RefrescarDGVservicios(listaServicios);
                RefrescarDgvCombos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarDgvCombos()
        {
            this.listaCombos = blCombo.ConsultarCombos();
            this.dgvCombos.DataSource = null;
            this.dgvCombos.DataSource = listaCombos;

            this.dgvCombos.Columns["ID"].Visible = false;
            this.dgvCombos.Columns["Activo"].Visible = false;

            this.dgvCombos.Refresh();
            this.dgvCombos.ClearSelection();
        }

        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(e.KeyChar <= 57 && e.KeyChar >= 48) && (e.KeyChar != (char)Keys.Back))
            {
                e.KeyChar = (char)Keys.None;
            }
        }

        private void FrmCombos_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.formPadre.Show();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvCombos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvCombos.SelectedRows.Count > 0)
                {
                    lbServiciosCombo.Items.Clear();

                    int id = Convert.ToInt32(this.dgvCombos.SelectedRows[0].Cells["ID"].Value);
                    ComboBE comboSeleccioando = listaCombos.Find(c => c.ID == id);

                    foreach (ServicioBE servicio in comboSeleccioando.Servicios)
                    {
                        lbServiciosCombo.Items.Add($"{servicio.Nombre}\r");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarDGVservicios(List<ServicioBE> pLista)
        {

            this.dgvServicios.DataSource = null;
            this.dgvServicios.DataSource = pLista;
            this.dgvServicios.Refresh();

            this.dgvServicios.Columns["Numero"].Visible = false;
            this.dgvServicios.Columns["Nombre"].Width = 175;
            this.dgvServicios.Columns["ID"].Visible = false;
            this.dgvServicios.Columns["Activo"].Visible = false;
            this.dgvServicios.Columns["Precio"].DefaultCellStyle.Format = "C2";
            this.dgvServicios.Columns["Consumido"].Visible = false;

        }

        private void btnAñadir_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvServicios.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Debe seleccionar un servicio para añadir", "Atención",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvServicios.SelectedRows[0].Cells["ID"].Value);
                ServicioBE servicioSeleccionado = listaServicios.Find(x => x.ID == id);

                listaServiciosSeleccionados.Add(servicioSeleccionado);
                listaServicios.Remove(servicioSeleccionado);

                RefrescarDGVservicios(listaServicios);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnEliminar_Click_1(object sender, EventArgs e)
        {

            try
            {
                if (dgvCombos.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar un combo", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                string comboNombre = Convert.ToString(dgvCombos.SelectedRows[0].Cells["Nombre"].Value);
                int id = Convert.ToInt32(dgvCombos.SelectedRows[0].Cells["ID"].Value);
                int vinculados = blCombo.ClientesConComboVinculado(id);

                if (vinculados > 0)
                {

                    MessageBox.Show($"El combo no puede ser eliminado en este momento. \r" +
                                                      $"Hay {vinculados} clientes vinculados al combo.\r" +
                                                      $"Desvincule el combo de los clientes y vuelva a intentarlo.", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }


                DialogResult result = MessageBox.Show($"¿Seguro desea dar de baja el combo {comboNombre}?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result != DialogResult.OK) return;

                blCombo.Baja(id);
                RefrescarDgvCombos();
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
                if (dgvCombos.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar un combo", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvCombos.SelectedRows[0].Cells["ID"].Value);
                ComboBE comboSeleccionado = listaCombos.Find(c => c.ID == id);


                string nuevoNombre = Interaction.InputBox("Ingrese el nuevo nombre del combo: ", "Nuevo nombre de combo", comboSeleccionado.Nombre);

                if (string.IsNullOrEmpty(nuevoNombre))
                {

                    MessageBox.Show("Nombre del combo ingresado inválido", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                comboSeleccionado.Nombre = nuevoNombre;
                blCombo.Modificar(comboSeleccionado);

                MessageBox.Show("Modificación exitosa", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefrescarDgvCombos();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAlta_Click_1(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrEmpty(txtNombre.Text))
                {

                    MessageBox.Show("Nombre del combo ingresado inválido", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (dgvServicios.Rows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar al menos 1 servicio al crear el combo", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }


                string strServicios = "";

                foreach (DataGridViewRow  servicio in dgvServicios.Rows)
                {
                    strServicios += $"-{servicio.Cells["Nombre"].Value.ToString()}\r";
                    int id = Convert.ToInt32(servicio.Cells["ID"].Value);

                    listaServiciosSeleccionados.Add(listaServicios.Find(x => x.ID == id));
                }

                if (listaServiciosSeleccionados.Count < 1)
                {
                    MessageBox.Show("Lista de servicios vacía. Contacte con el administrador del sistema.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;

                }

                DialogResult result = MessageBox.Show("Confirme el combo a dar de alta:\r" +
                                                      $"[Nombre] {txtNombre.Text}\r" +
                                                      $"[Servicios]\r" +
                                                      $"{strServicios}", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                

                if (result != DialogResult.OK)
                {

                    MessageBox.Show("Operación cancelada", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                ComboBE combo = new ComboBE(txtNombre.Text, listaServiciosSeleccionados);

                blCombo.Alta(combo);

                listaServiciosSeleccionados.Clear();
                listaServicios = blServicio.ConsultarServicios();
                txtNombre.Clear();
                RefrescarDgvCombos();
                RefrescarDGVservicios(listaServicios);



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
