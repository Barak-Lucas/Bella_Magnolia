using Bella_Magnolia;
using L1_GUI.Forms.Pop_Ups;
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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L1_GUI.Forms.Principales
{
    public partial class frmServicios : Form
    {
        Form formBienvenida;
        ServicioBL blServicio;
        List<ServicioBE> listaServicios;
        public frmServicios(Form pFormBienvenida)
        {


            try
            {
                InitializeComponent();
                this.formBienvenida = pFormBienvenida;
                this.blServicio = new ServicioBL();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmServicios_Load(object sender, EventArgs e)
        {

            try
            {
                CultureInfo cultura = new CultureInfo("es-AR");
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;

                this.dgvServicios.MultiSelect = false;
                this.dgvServicios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {

            try
            {
                string nombre = txtNombre.Text;
                string desc = txtDescr.Text;
                bool parseOK = Decimal.TryParse(txtPrecio.Text, new CultureInfo("es-AR"), out decimal precio);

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

                bool respuesta = blServicio.Alta(new ServicioBE(nombre, precio, desc));
                if (!respuesta)
                {
                    MessageBox.Show("El nombre ingresado ya pertenece a un servicio con estado \"Dado de baja\".\r" +
                                    "Se ha reactivado el servicio existente.", "Informacíón", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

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
                this.listaServicios = blServicio.ConsultarServicios();
                this.dgvServicios.DataSource = null;
                this.dgvServicios.DataSource = listaServicios.Where(c => c.Activo == true).ToList();
                this.dgvServicios.Refresh();
                ConfigurarVistaDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarVistaDGV()
        {
            this.dgvServicios.Columns["Numero"].Width = 150;
            this.dgvServicios.Columns["Nombre"].Width = 175;
            this.dgvServicios.Columns["Descripcion"].Width = 300;
            this.dgvServicios.Columns["ID"].Visible = false;
            this.dgvServicios.Columns["Activo"].Visible = false;
            this.dgvServicios.Columns["Precio"].DefaultCellStyle.Format = "C2";
            this.dgvServicios.Columns["Consumido"].Visible = false;

        }

        private void frmServicios_FormClosed(object sender, FormClosedEventArgs e)
        {

            try
            {
                this.formBienvenida.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 57 && e.KeyChar < 48 &&
                 e.KeyChar != (char)Keys.Back &&
                 e.KeyChar != (char)Keys.OemPeriod &&
                 e.KeyChar != (char)Keys.Oemcomma)
            {
                e.KeyChar = (char)Keys.None;
            }
        }

        private void txtBuscarPorNombre_TextChanged(object sender, EventArgs e)
        {

            try
            {
                string patron = txtBuscarPorNombre.Text.Trim();
                Regex reNombre = new Regex(patron, RegexOptions.IgnoreCase);

                dgvServicios.DataSource = null;
                dgvServicios.DataSource = (from s in listaServicios where reNombre.IsMatch(s.ToString().Remove(0, 5)) select s).ToList();
                dgvServicios.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscarPorNumero_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string patron = txtBuscarPorNumero.Text.Trim();
                Regex reNumero = new Regex(patron);

                dgvServicios.DataSource = null;
                dgvServicios.DataSource = (from s in listaServicios where reNumero.IsMatch(s.Numero) select s).ToList();
                dgvServicios.Refresh();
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
                if (dgvServicios.SelectedRows.Count < 1)
                    MessageBox.Show("Seleccione un servicio de la grilla", "Ateción", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                int idServicio = Convert.ToInt32(dgvServicios.SelectedRows[0].Cells["ID"].Value);

                ServicioBE servicioModif = blServicio.BuscarServicio(idServicio);

                FrmModifServicio frmModif = new FrmModifServicio(servicioModif, () => RefrescarDGV());
                frmModif.ShowDialog();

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
                if (dgvServicios.SelectedRows.Count < 1)
                    MessageBox.Show("Debe seleccionar un servicio de la grilla", "Ateción", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                int idServicio = Convert.ToInt32(dgvServicios.SelectedRows[0].Cells["ID"].Value);
                string nombre = dgvServicios.SelectedRows[0].Cells["Nombre"].Value.ToString();
                string numero = dgvServicios.SelectedRows[0].Cells["Numero"].Value.ToString();

                DialogResult result = MessageBox.Show($"¿Desea eliminar el servicio [{numero}] - {nombre}?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result != DialogResult.OK)
                {
                    MessageBox.Show("Operación cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!blServicio.Baja(idServicio))
                {
                    MessageBox.Show("Ocurrió un error durante la eliminación. No se produjo exception. Contacte con el administrador del sistema", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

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
