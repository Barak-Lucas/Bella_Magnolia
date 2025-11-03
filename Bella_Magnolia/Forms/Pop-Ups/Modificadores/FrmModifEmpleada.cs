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

namespace L1_GUI.Forms.Pop_Ups.Modificadores
{
    public partial class FrmModifEmpleada : Form
    {
        EmpleadaBE empleadaModif;
        EmpleadaBL blEmpleada;
        public FrmModifEmpleada(EmpleadaBE pEmpleadaModif)
        {
           


            try
            {
                InitializeComponent();
                this.blEmpleada = new EmpleadaBL();
                this.empleadaModif = pEmpleadaModif;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Eventos MISC
        private void txtDia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 57 && e.KeyChar >= 48) || (e.KeyChar == (char)Keys.Back))
            {
                if (txtDia.Text.Length == 1 && e.KeyChar != (char)Keys.Back)
                {
                    txtMes.Focus();
                }
            }
            else
            {
                e.KeyChar = (char)Keys.None;
            }

        }

        private void txtMes_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 57 && e.KeyChar >= 48) || (e.KeyChar == (char)Keys.Back))
            {
                if (txtMes.Text.Length == 1 && e.KeyChar != (char)Keys.Back)
                {
                    txtAño.Focus();
                }
            }
            else
            {
                e.KeyChar = (char)Keys.None;
            }
        }

        private void txtAño_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(e.KeyChar <= 57 && e.KeyChar >= 48) && !(e.KeyChar == (char)Keys.Back))
            {
                e.KeyChar = (char)Keys.None;
            }

        }

        private void txtDNI_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(e.KeyChar <= 57 && e.KeyChar >= 48) && !(e.KeyChar == (char)Keys.Back))
            {
                e.KeyChar = (char)Keys.None;
            }
        }

        #endregion

        private void FrmModifEmpleada_Load(object sender, EventArgs e)
        {

            try
            {
                this.blEmpleada = new EmpleadaBL();

                txtNombre.Text = empleadaModif.Nombre;
                txtApellido.Text = empleadaModif.Apellido;
                txtWhatsApp.Text = empleadaModif.WhatsApp;
                txtDNI.Text = empleadaModif.DNI.ToString();
                txtDia.Text = empleadaModif.Nacimiento.Value.Day.ToString();
                txtMes.Text = empleadaModif.Nacimiento.Value.Month.ToString();
                txtAño.Text = empleadaModif.Nacimiento.Value.Year.ToString();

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
                string nombre = string.IsNullOrEmpty(txtNombre.Text) ? "N/A" : txtNombre.Text;
                string apellido = string.IsNullOrEmpty(txtNombre.Text) ? "N/A" : txtApellido.Text;
                string telefono = string.IsNullOrEmpty(txtWhatsApp.Text) ? "N/A" : txtWhatsApp.Text;
                string fechaImput = $"{txtDia.Text}/{txtMes.Text}/{txtAño.Text}";

                bool dniParse = Int32.TryParse(txtDNI.Text, out int dniParseado);
                bool fechaParse = DateOnly.TryParse(fechaImput, new System.Globalization.CultureInfo("es-AR"), out DateOnly fechaConvertida);

                //Confirmar que no desea ingresar fecha de nacimiento. 
                if (!fechaParse)
                {

                    DialogResult result1 = MessageBox.Show("La fecha de nacimiento ingresada no es válida.\r" +
                                                          "¿Desea continuar sin fecha de nacimiento? (Puede modificarla más tarde)", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if (result1 != DialogResult.OK) return;
                    else fechaConvertida = new DateOnly(01, 01, 01);

                }
                //Solicitar DNI
                if (!dniParse)
                {
                    MessageBox.Show("De ingresar el DNI del empleada", "Información requerida", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }


                DialogResult result2 = MessageBox.Show($"Confirme los cambios realizados:\r" +
                                                      $"Nombre: [{empleadaModif.Nombre}] ➡ [{nombre}]\r" +
                                                      $"Apellido: [{empleadaModif.Apellido}] ➡ [{apellido}]\r" +
                                                      $"DNI: [{empleadaModif.DNI}] ➡ [{dniParseado}]\r" +
                                                      $"WhatsApp: [{empleadaModif.WhatsApp}] ➡ [{telefono}]\r" +
                                                      $"Fecha de nacimiento: [{empleadaModif.Nacimiento}] ➡ [{fechaConvertida}]", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result2 != DialogResult.OK)
                {
                    MessageBox.Show("Modificación cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                EmpleadaBE empleadaNuevosDatos = new EmpleadaBE(nombre, apellido, dniParseado, telefono, fechaConvertida);
                empleadaNuevosDatos.ID = empleadaModif.ID;
                blEmpleada.Modificar(empleadaNuevosDatos);

                MessageBox.Show("Modificación exitosa", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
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

