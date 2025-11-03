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
using L2_BE;

namespace L1_GUI.Forms.Principales.Base_de_Datos
{
    public partial class FrmBitacora : Form
    {
        Form frmPadre;
        BitacoraBL bitacoraBL = new BitacoraBL();
        public FrmBitacora(Form pFrmPadre)
        {
           


            try
            {
                InitializeComponent();
                this.frmPadre = pFrmPadre;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmBitacora_Load(object sender, EventArgs e)
        {

            try
            {
                this.dgvBitacora.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                RefrescarDGV(bitacoraBL.GetEntradasBitacora());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void RefrescarDGV(List<BitacoraBE> pLista)
        {

            try
            {
                this.dgvBitacora.DataSource = null;
                this.dgvBitacora.DataSource = pLista;
                this.dgvBitacora.Refresh();

                this.dgvBitacora.Columns["Autor"].Width = 200;
                this.dgvBitacora.Columns["ID"].Visible = false;
                this.dgvBitacora.Columns["Fecha"].DefaultCellStyle.Format = "dd 'de' MMMM 'del' yyyy";
                this.dgvBitacora.Columns["Fecha"].Width = 200;

                this.dgvBitacora.Columns["Hora"].DefaultCellStyle.Format = "HH:mm'hs'";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void rbBack_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                RefrescarDGV(bitacoraBL.GetEntradasBitacora().Where(b => b.Operacion == BitacoraBE.Entrada.Backup).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void rbRestore_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                RefrescarDGV(bitacoraBL.GetEntradasBitacora().Where(b => b.Operacion == BitacoraBE.Entrada.Restore).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void rbTodo_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                RefrescarDGV(bitacoraBL.GetEntradasBitacora());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void FrmBitacora_FormClosed(object sender, FormClosedEventArgs e)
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
