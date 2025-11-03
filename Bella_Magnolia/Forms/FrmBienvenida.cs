using L1_GUI.Forms.Pop_Ups.Cobros;
using L1_GUI.Forms.Principales;
using L1_GUI.Forms.Principales.Base_de_Datos;
using L1_GUI.Forms.Principales.ClienteVIP;
using L1_GUI.Forms.Principales.Cobros;
using L1_GUI.Forms.Principales.Metricas;
using L1_GUI.Forms.Principales.Servivios;
using L1_GUI.Forms.Principales.Turnos;
using L1_GUI.Forms.Principales.Usuarios;
using L1_GUI.Forms.Principales.Venta;
using L2_BE;
using L3_BL;

namespace Bella_Magnolia
{
    public partial class FrmBienvenida : Form
    {
        public static List<ToolStripMenuItem> menus;
        UsuarioBE usuarioLoggeado;
        UsuarioBL blUsuario;
        PermisoBL blPermiso;
        RolBL blROL;
        List<Permiso> listaPermisos;
        Form frmLogin;

        public FrmBienvenida(UsuarioBE pUsuarioLoggeado, Form pFrmLoggin)
        {


            try
            {
                InitializeComponent();
                blPermiso = new PermisoBL();
                blUsuario = new UsuarioBL();
                blROL = new RolBL();
                usuarioLoggeado = pUsuarioLoggeado;
                this.frmLogin = pFrmLoggin;

                OcultarMenuItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmBienvenida_Load(object sender, EventArgs e)
        {
            try
            {
                MostrarItemsSegunPermiso(usuarioLoggeado.Permisos);
                ConfigurarComponentes();
                menus = new List<ToolStripMenuItem>();
                foreach (ToolStripMenuItem item in menuStrip1.Items)
                {
                    menus.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OcultarMenuItems()
        {

            try
            {
                if (this.menuStrip1 != null)
                {
                    foreach (ToolStripMenuItem item in menuStrip1.Items)
                    {
                        if (item is ToolStripMenuItem menuItem)
                        {
                            menuItem.Visible = false;
                            if (menuItem.DropDownItems.Count > 0) { OcultarMenuSubItems(menuItem.DropDownItems); }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void OcultarMenuSubItems(ToolStripItemCollection pItems)
        {
            foreach (ToolStripItem item in pItems)
            {
                if (item is ToolStripItem subMenuItem)
                {
                    subMenuItem.Visible = false;
                }
            }
        }

        private void MostrarItemsSegunPermiso(List<Permiso> pPermisosUsuario)
        {

            try
            {
                foreach (ToolStripItem item in menuStrip1.Items)
                {
                    if (item is ToolStripMenuItem menuItem)
                    {
                        if (menuItem.DropDownItems.Count > 0)
                        {
                            MostrarSubItemsSegunPermiso(menuItem, pPermisosUsuario);
                        }
                        if (TienePermiso(menuItem.Text, pPermisosUsuario))
                        {
                            menuItem.Visible = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void MostrarSubItemsSegunPermiso(ToolStripMenuItem pMenuItem, List<Permiso> pPermisosUsuario)
        {

            try
            {
                bool algunSubItemVisible = false;
                foreach (ToolStripItem subItem in pMenuItem.DropDownItems)
                {
                    if (subItem is ToolStripMenuItem subMenuItem)
                    {
                        //Si el sub item tiene a su ves sub item ---> recursiva
                        if (subMenuItem.DropDownItems.Count > 0)
                        {
                            MostrarSubItemsSegunPermiso(subMenuItem, pPermisosUsuario);
                        }
                        if (TienePermiso(subItem.Text, pPermisosUsuario))
                        {
                            subMenuItem.Visible = true;
                            algunSubItemVisible = true;
                        }
                    }
                }
                if (algunSubItemVisible)
                {
                    pMenuItem.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private bool TienePermiso(string pNombreItem, List<Permiso> pPermisosUsuario)
        {
            return pPermisosUsuario.Any(p => p.Nombre.Equals(pNombreItem, StringComparison.OrdinalIgnoreCase));
        }

        private void ConfigurarComponentes()
        {

            try
            {
                this.Text = $"Menú principal - Usuario [{usuarioLoggeado.Nombre}]";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void cerrarSesiónToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {

                DialogResult result = MessageBox.Show("¿Cerrar sesión?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result != DialogResult.OK) return;

                frmLogin.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }



        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("¿Desea cerrar el sistema?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result != DialogResult.OK) return;

                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void carteraDeClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();

                FrmCarteraDeClientes frmCartera = new FrmCarteraDeClientes(this);
                frmCartera.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gestionarClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();

                FrmGestionarClientes frmGestionar = new FrmGestionarClientes(this);
                frmGestionar.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gestionarServiciosToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();

                frmServicios frmServicios = new frmServicios(this);
                frmServicios.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gestionarTurnosToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();

                FrmRegistrarTurno frmTurnos = new FrmRegistrarTurno(this);
                frmTurnos.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void recordatoriosToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {

                FrmRecordatorios frmRecordatorios = new FrmRecordatorios();
                frmRecordatorios.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void históricoDeTurnosToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();
                FrmHistoricoTurnos frmHistorico = new FrmHistoricoTurnos(this);
                frmHistorico.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void crearBackupToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();
                FrmCrearBackup frmBackup = new FrmCrearBackup(this, usuarioLoggeado);
                frmBackup.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void restaurarSistemaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Hide();
                FrmRestore frmRestore = new FrmRestore(this, usuarioLoggeado);
                frmRestore.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void consultarBitácoraToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                FrmBitacora frmBitacora = new FrmBitacora(this);
                this.Hide();
                frmBitacora.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void altaBajaModifUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();
                FrmUsuarios frmUsuarios = new FrmUsuarios(this, usuarioLoggeado);
                frmUsuarios.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void permisosToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();
                FrmPermisos frmPermisos = new FrmPermisos(this);
                frmPermisos.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmBienvenida_FormClosed(object sender, FormClosedEventArgs e)
        {

            try
            {
                this.frmLogin.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void historialDeCobrosToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();
                FrmCobro frmCobro = new FrmCobro(this);
                frmCobro.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gestionarDescuentosToolStripMenuItem1_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();
                FrmDescuentos frmDto = new FrmDescuentos(this);
                frmDto.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gestionarDescuentosToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();
                FrmHistoricoCobros frmHistCobros = new FrmHistoricoCobros(this);
                frmHistCobros.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void empleadasToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                try
                {
                    this.Hide();
                    FrmEmpleadas frmEmpleadas = new FrmEmpleadas(this);
                    frmEmpleadas.ShowDialog();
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

        private void métricasToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();
                FrmDashboard frmDashboard = new FrmDashboard(this);
                frmDashboard.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void metodosDePagoToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();
                FormMetodosPago frmMetodoPago = new FormMetodosPago(this);
                frmMetodoPago.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void gestionarCombosToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            try
            {
                this.Hide();
                FrmCombos frmCombo = new FrmCombos(this);
                frmCombo.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            try
            {
                this.Hide();
                FrmComboCliente frmCombCliente = new FrmComboCliente(this);
                frmCombCliente.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void cobrarMembresiaToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                this.Hide();
                FrmMembresia frmMembresia = new FrmMembresia(this);
                frmMembresia.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void venderToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {

                this.Hide();
                FrmVender frmVender = new FrmVender(this, usuarioLoggeado);
                frmVender.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void inventarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmStock frmStock = new FrmStock(this);
            frmStock.ShowDialog();
        }
    }
}
