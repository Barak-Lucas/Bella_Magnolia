using L2_BE;
using L3_BL;

namespace L1_GUI.Forms.Pop_Ups
{
    public partial class FrmBuscarCombo : Form
    {
        public ComboBE ComboSeleccionado { get; private set; }


        ClienteBE clienteCombo;
        List<ComboBE> listaCombos;
        ComboBL blCombo;

        public FrmBuscarCombo(ClienteBE pClienteCombo)
        {
           


            try
            {
                InitializeComponent();
                this.clienteCombo = pClienteCombo;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FrmBuscarCombo_Load(object sender, EventArgs e)
        {

            try
            {
                this.blCombo = new ComboBL();
                this.dgvCombos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                this.dgvCombos.MultiSelect = false;
                this.label1.Text += $"[{clienteCombo}]";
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
        private void btnSeleccionar_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvCombos.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar un combo", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvCombos.SelectedRows[0].Cells["ID"].Value);
                this.ComboSeleccionado = listaCombos.Find(x => x.ID == id);


                DialogResult result = MessageBox.Show($"¿Asignar combo [{ComboSeleccionado.Nombre}] a cliente {clienteCombo}?\r" +
                                                      $"Una vez asignado un combo, no se puede asignar un segundo combo a no ser que se elimine el primero.", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result != DialogResult.OK)
                    return;

                blCombo.AsignarComboCliente(this.ComboSeleccionado, clienteCombo);


                MessageBox.Show("¡Combo asignado!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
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
    }
}
