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

namespace L1_GUI.Forms.Principales.Base_de_Datos
{
    public partial class FrmCrearBackup : Form
    {
        Form frmPadre;
        BitacoraBL blBitacora;
        UsuarioBE usuarioLoggeado;
        public FrmCrearBackup(Form pFrmPadre , UsuarioBE pUsuario)
        {
            

            try
            {
                InitializeComponent();

                this.usuarioLoggeado = pUsuario;
                this.blBitacora = new BitacoraBL();
                this.frmPadre = pFrmPadre;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void FrmCrearBackup_Load(object sender, EventArgs e)
        {

            try
            {
                this.dgvBackups.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarDGV()
        {
            this.dgvBackups.DataSource = null;
            this.dgvBackups.DataSource = blBitacora.GetEntradasBitacoraBackups();
            this.dgvBackups.Refresh();

            this.dgvBackups.Columns["Operacion"].Visible = false;
            this.dgvBackups.Columns["Autor"].Width = 200;
            this.dgvBackups.Columns["ID"].Visible = false;
            this.dgvBackups.Columns["Fecha"].DefaultCellStyle.Format = "dd 'de' MMMM 'del' yyyy";
            this.dgvBackups.Columns["Fecha"].Width = 200;
            this.dgvBackups.Columns["Fecha"].HeaderText = "Fecha de creación";
            this.dgvBackups.Columns["Hora"].DefaultCellStyle.Format = "HH:mm'hs'";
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

        private void FrmCrearBackup_FormClosed(object sender, FormClosedEventArgs e)
        {

            try
            {
                frmPadre.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCrear_Click(object sender, EventArgs e)
        {

            try
            {
                blBitacora.CrearBackup(this.usuarioLoggeado);
                RefrescarDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}
