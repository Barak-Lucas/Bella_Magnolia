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
    public partial class FrmRestore : Form
    {
        Form frmPadre;
        BitacoraBL blBitacora;
        UsuarioBE usuarioLoggeado;
        public FrmRestore(Form pFormPadre, UsuarioBE pUsaurio)
        {
           

            try
            {
                InitializeComponent();
                this.usuarioLoggeado = pUsaurio;
                this.blBitacora = new BitacoraBL();
                this.frmPadre = pFormPadre;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmRestore_Load(object sender, EventArgs e)
        {
            RefrescarLB();
        }

        private void RefrescarLB()
        {
            this.lbRestore.DataSource = null;
            this.lbRestore.DataSource = blBitacora.GetBackuspsDisponibles();
            this.lbRestore.Refresh();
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

        private void FrmRestore_FormClosed(object sender, FormClosedEventArgs e)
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

        private void btnRestore_Click(object sender, EventArgs e)
        {

            try
            {
                if(this.lbRestore.SelectedItems.Count < 1)
                {

                    MessageBox.Show("Debe seleccionar un backup de la lista", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                string fecha = lbRestore.SelectedItem.ToString().Remove(0,22).Remove(10);
                

                DialogResult result1 = MessageBox.Show($"¿Restaurar el sistema al día {fecha}?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if(result1 != DialogResult.OK)
                {

                    MessageBox.Show("Restore cancelado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult result2 = MessageBox.Show($"A no ser que cuente con un backup actualizado, esta operación NO ES REVERSIBLE ", "Confirme una vez más", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);

                if(result2 != DialogResult.OK)
                {
                    MessageBox.Show("Restore cancelado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string directorioBase = AppDomain.CurrentDomain.BaseDirectory;
                directorioBase = directorioBase.Remove(directorioBase.Length);
                 

                string okkkkk = directorioBase + "Backups" + lbRestore.SelectedItem.ToString();
                blBitacora.Restore(usuarioLoggeado, okkkkk);

                MessageBox.Show("¡Restore exitoso!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.lbRestore.ClearSelected();

                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
