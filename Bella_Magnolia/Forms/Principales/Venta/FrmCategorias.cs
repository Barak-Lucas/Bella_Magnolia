using L2_BE;
using L3_BL;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace L1_GUI.Forms.Principales.Venta
{
    public partial class FrmCategorias : Form
    {
        ProductoBL blProducto;
        public FrmCategorias()
        {

            try
            {
                InitializeComponent();
                this.blProducto = new ProductoBL();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void FrmCategorias_Load(object sender, EventArgs e)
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

        private void RefrescarDGV()
        {

            try
            {
                this.dgvCats.DataSource = null;
                this.dgvCats.DataSource = blProducto.ConsultarCategorias();
                this.dgvCats.Refresh();
                this.dgvCats.Columns["ID"].Visible = false;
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
                if (string.IsNullOrEmpty(txtNombre.Text))
                {

                    MessageBox.Show("La categoría creada debe tener un nombre", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                string nombre = txtNombre.Text;

                CategoriaBE categoria = new CategoriaBE(nombre);


                if (blProducto.ConsultarCategorias().Any(x => x.Nombre == nombre))
                {
                    MessageBox.Show("Ya existe una categoría con ese nombre", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                blProducto.AltaCategoria(categoria);

                RefrescarDGV();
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
                if (dgvCats.SelectedRows.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar una categoría para dar de baja", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                int id = Convert.ToInt32(dgvCats.SelectedRows[0].Cells["ID"].Value);
                CategoriaBE catBaja = blProducto.ConsultarCategorias().Find(x => x.ID == id);

                if (catBaja == null)
                {

                    MessageBox.Show("Surgió un error al dar de baja la categoría. No se encontró la categoría en la Basde de Datos.\rContacte con el administrador del sistema", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                blProducto.BajaCategoria(catBaja);

                MessageBox.Show("Categoría dada de baja", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvCats.SelectedRows.Count < 1)
            {

                MessageBox.Show("Debe seleccionar una categoría para modificar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            int id = Convert.ToInt32(dgvCats.SelectedRows[0].Cells["ID"].Value);
            List<CategoriaBE> categorias = blProducto.ConsultarCategorias();
            CategoriaBE catModif = categorias.Find(x => x.ID == id);

            if (catModif == null)
            {

                MessageBox.Show("Surgió un error modificar la categoría. No se encontró la categoría en la Basde de Datos.\rContacte con el administrador del sistema", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string nuevoNombre = Interaction.InputBox("Ingrese el nuevo nombre de la categoría", "Nuevo nombre", catModif.Nombre);

            if (String.IsNullOrEmpty(nuevoNombre))
            {
                MessageBox.Show("El nombre ingresado no es válido", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (categorias.Any(x => x.Nombre == nuevoNombre))
            {

                MessageBox.Show("El nombre ingresado ya está siendo utilizado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;

            }

            catModif.Nombre = nuevoNombre;
            blProducto.ModificarCategoria(catModif);


            MessageBox.Show("Categoría modificada", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void btnVolver_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
