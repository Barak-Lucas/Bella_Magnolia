namespace Bella_Magnolia
{
    partial class FrmBienvenida
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            inicioToolStripMenuItem = new ToolStripMenuItem();
            cerrarSesiónToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            altaToolStripMenuItem = new ToolStripMenuItem();
            carteraDeClientesToolStripMenuItem = new ToolStripMenuItem();
            gestionDeTurnosToolStripMenuItem = new ToolStripMenuItem();
            gestionarTurnosToolStripMenuItem = new ToolStripMenuItem();
            recordatoriosToolStripMenuItem = new ToolStripMenuItem();
            históricoDeTurnosToolStripMenuItem = new ToolStripMenuItem();
            gestionDeCobrosToolStripMenuItem = new ToolStripMenuItem();
            historialDeCobrosToolStripMenuItem = new ToolStripMenuItem();
            gestionarDescuentosToolStripMenuItem1 = new ToolStripMenuItem();
            metodosDePagoToolStripMenuItem = new ToolStripMenuItem();
            gestionarDescuentosToolStripMenuItem = new ToolStripMenuItem();
            membresiasToolStripMenuItem = new ToolStripMenuItem();
            cobrarMembresiaToolStripMenuItem = new ToolStripMenuItem();
            combosToolStripMenuItem = new ToolStripMenuItem();
            gestionarCombosToolStripMenuItem = new ToolStripMenuItem();
            cToolStripMenuItem = new ToolStripMenuItem();
            serviciosToolStripMenuItem = new ToolStripMenuItem();
            gestionarServiciosToolStripMenuItem = new ToolStripMenuItem();
            empleadasToolStripMenuItem = new ToolStripMenuItem();
            ventaStripMenuItem = new ToolStripMenuItem();
            venderToolStripMenuItem = new ToolStripMenuItem();
            inventarioToolStripMenuItem = new ToolStripMenuItem();
            gestionDeUsuariosToolStripMenuItem = new ToolStripMenuItem();
            métricasToolStripMenuItem = new ToolStripMenuItem();
            gestiónDeToolStripMenuItem = new ToolStripMenuItem();
            altaBajaModifUsuarioToolStripMenuItem = new ToolStripMenuItem();
            permisosToolStripMenuItem = new ToolStripMenuItem();
            gestiónDeBaseDeDatosToolStripMenuItem = new ToolStripMenuItem();
            crearBackupToolStripMenuItem = new ToolStripMenuItem();
            restaurarSistemaToolStripMenuItem = new ToolStripMenuItem();
            consultarBitácoraToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackgroundImageLayout = ImageLayout.None;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { inicioToolStripMenuItem, clientesToolStripMenuItem, gestionDeTurnosToolStripMenuItem, gestionDeCobrosToolStripMenuItem, membresiasToolStripMenuItem, serviciosToolStripMenuItem, ventaStripMenuItem, gestionDeUsuariosToolStripMenuItem, gestiónDeToolStripMenuItem, gestiónDeBaseDeDatosToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(1422, 30);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // inicioToolStripMenuItem
            // 
            inicioToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cerrarSesiónToolStripMenuItem, salirToolStripMenuItem });
            inicioToolStripMenuItem.Name = "inicioToolStripMenuItem";
            inicioToolStripMenuItem.Size = new Size(59, 24);
            inicioToolStripMenuItem.Text = "Inicio";
            // 
            // cerrarSesiónToolStripMenuItem
            // 
            cerrarSesiónToolStripMenuItem.Name = "cerrarSesiónToolStripMenuItem";
            cerrarSesiónToolStripMenuItem.Size = new Size(177, 26);
            cerrarSesiónToolStripMenuItem.Text = "Cerrar sesión";
            cerrarSesiónToolStripMenuItem.Click += cerrarSesiónToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(177, 26);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // clientesToolStripMenuItem
            // 
            clientesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { altaToolStripMenuItem, carteraDeClientesToolStripMenuItem });
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(75, 24);
            clientesToolStripMenuItem.Text = "Clientes";
            // 
            // altaToolStripMenuItem
            // 
            altaToolStripMenuItem.Name = "altaToolStripMenuItem";
            altaToolStripMenuItem.Size = new Size(215, 26);
            altaToolStripMenuItem.Text = "Gestionar clientes";
            altaToolStripMenuItem.Click += gestionarClientesToolStripMenuItem_Click;
            // 
            // carteraDeClientesToolStripMenuItem
            // 
            carteraDeClientesToolStripMenuItem.Name = "carteraDeClientesToolStripMenuItem";
            carteraDeClientesToolStripMenuItem.Size = new Size(215, 26);
            carteraDeClientesToolStripMenuItem.Text = "Cartera de clientes";
            carteraDeClientesToolStripMenuItem.Click += carteraDeClientesToolStripMenuItem_Click;
            // 
            // gestionDeTurnosToolStripMenuItem
            // 
            gestionDeTurnosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { gestionarTurnosToolStripMenuItem, recordatoriosToolStripMenuItem, históricoDeTurnosToolStripMenuItem });
            gestionDeTurnosToolStripMenuItem.Name = "gestionDeTurnosToolStripMenuItem";
            gestionDeTurnosToolStripMenuItem.Size = new Size(65, 24);
            gestionDeTurnosToolStripMenuItem.Text = "Turnos";
            // 
            // gestionarTurnosToolStripMenuItem
            // 
            gestionarTurnosToolStripMenuItem.Name = "gestionarTurnosToolStripMenuItem";
            gestionarTurnosToolStripMenuItem.Size = new Size(218, 26);
            gestionarTurnosToolStripMenuItem.Text = "Gestionar turnos";
            gestionarTurnosToolStripMenuItem.Click += gestionarTurnosToolStripMenuItem_Click;
            // 
            // recordatoriosToolStripMenuItem
            // 
            recordatoriosToolStripMenuItem.Name = "recordatoriosToolStripMenuItem";
            recordatoriosToolStripMenuItem.Size = new Size(218, 26);
            recordatoriosToolStripMenuItem.Text = "Recordatorios";
            recordatoriosToolStripMenuItem.Click += recordatoriosToolStripMenuItem_Click;
            // 
            // históricoDeTurnosToolStripMenuItem
            // 
            históricoDeTurnosToolStripMenuItem.Name = "históricoDeTurnosToolStripMenuItem";
            históricoDeTurnosToolStripMenuItem.Size = new Size(218, 26);
            históricoDeTurnosToolStripMenuItem.Text = "Histórico de turnos";
            históricoDeTurnosToolStripMenuItem.Click += históricoDeTurnosToolStripMenuItem_Click;
            // 
            // gestionDeCobrosToolStripMenuItem
            // 
            gestionDeCobrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { historialDeCobrosToolStripMenuItem, gestionarDescuentosToolStripMenuItem1, metodosDePagoToolStripMenuItem, gestionarDescuentosToolStripMenuItem });
            gestionDeCobrosToolStripMenuItem.Name = "gestionDeCobrosToolStripMenuItem";
            gestionDeCobrosToolStripMenuItem.Size = new Size(70, 24);
            gestionDeCobrosToolStripMenuItem.Text = "Cobros";
            // 
            // historialDeCobrosToolStripMenuItem
            // 
            historialDeCobrosToolStripMenuItem.Name = "historialDeCobrosToolStripMenuItem";
            historialDeCobrosToolStripMenuItem.Size = new Size(218, 26);
            historialDeCobrosToolStripMenuItem.Text = "Nuevo cobro";
            historialDeCobrosToolStripMenuItem.Click += historialDeCobrosToolStripMenuItem_Click;
            // 
            // gestionarDescuentosToolStripMenuItem1
            // 
            gestionarDescuentosToolStripMenuItem1.Name = "gestionarDescuentosToolStripMenuItem1";
            gestionarDescuentosToolStripMenuItem1.Size = new Size(218, 26);
            gestionarDescuentosToolStripMenuItem1.Text = "Descuentos";
            gestionarDescuentosToolStripMenuItem1.Click += gestionarDescuentosToolStripMenuItem1_Click;
            // 
            // metodosDePagoToolStripMenuItem
            // 
            metodosDePagoToolStripMenuItem.Name = "metodosDePagoToolStripMenuItem";
            metodosDePagoToolStripMenuItem.Size = new Size(218, 26);
            metodosDePagoToolStripMenuItem.Text = "Metodos de Pago";
            metodosDePagoToolStripMenuItem.Click += metodosDePagoToolStripMenuItem_Click;
            // 
            // gestionarDescuentosToolStripMenuItem
            // 
            gestionarDescuentosToolStripMenuItem.Name = "gestionarDescuentosToolStripMenuItem";
            gestionarDescuentosToolStripMenuItem.Size = new Size(218, 26);
            gestionarDescuentosToolStripMenuItem.Text = "Historial de cobros";
            gestionarDescuentosToolStripMenuItem.Click += gestionarDescuentosToolStripMenuItem_Click;
            // 
            // membresiasToolStripMenuItem
            // 
            membresiasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cobrarMembresiaToolStripMenuItem, combosToolStripMenuItem });
            membresiasToolStripMenuItem.Name = "membresiasToolStripMenuItem";
            membresiasToolStripMenuItem.Size = new Size(99, 24);
            membresiasToolStripMenuItem.Text = "Cliente V.I.P.";
            // 
            // cobrarMembresiaToolStripMenuItem
            // 
            cobrarMembresiaToolStripMenuItem.Name = "cobrarMembresiaToolStripMenuItem";
            cobrarMembresiaToolStripMenuItem.Size = new Size(166, 26);
            cobrarMembresiaToolStripMenuItem.Text = "Membresia";
            cobrarMembresiaToolStripMenuItem.Click += cobrarMembresiaToolStripMenuItem_Click;
            // 
            // combosToolStripMenuItem
            // 
            combosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { gestionarCombosToolStripMenuItem, cToolStripMenuItem });
            combosToolStripMenuItem.Name = "combosToolStripMenuItem";
            combosToolStripMenuItem.Size = new Size(166, 26);
            combosToolStripMenuItem.Text = "Combos";
            // 
            // gestionarCombosToolStripMenuItem
            // 
            gestionarCombosToolStripMenuItem.Name = "gestionarCombosToolStripMenuItem";
            gestionarCombosToolStripMenuItem.Size = new Size(253, 26);
            gestionarCombosToolStripMenuItem.Text = "Gestionar combos";
            gestionarCombosToolStripMenuItem.Click += gestionarCombosToolStripMenuItem_Click_1;
            // 
            // cToolStripMenuItem
            // 
            cToolStripMenuItem.Name = "cToolStripMenuItem";
            cToolStripMenuItem.Size = new Size(253, 26);
            cToolStripMenuItem.Text = "Asignar combo a cliente";
            cToolStripMenuItem.Click += cToolStripMenuItem_Click_1;
            // 
            // serviciosToolStripMenuItem
            // 
            serviciosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { gestionarServiciosToolStripMenuItem, empleadasToolStripMenuItem });
            serviciosToolStripMenuItem.Name = "serviciosToolStripMenuItem";
            serviciosToolStripMenuItem.Size = new Size(81, 24);
            serviciosToolStripMenuItem.Text = "Servicios";
            // 
            // gestionarServiciosToolStripMenuItem
            // 
            gestionarServiciosToolStripMenuItem.Name = "gestionarServiciosToolStripMenuItem";
            gestionarServiciosToolStripMenuItem.Size = new Size(215, 26);
            gestionarServiciosToolStripMenuItem.Text = "Gestionar servicios";
            gestionarServiciosToolStripMenuItem.Click += gestionarServiciosToolStripMenuItem_Click;
            // 
            // empleadasToolStripMenuItem
            // 
            empleadasToolStripMenuItem.Name = "empleadasToolStripMenuItem";
            empleadasToolStripMenuItem.Size = new Size(215, 26);
            empleadasToolStripMenuItem.Text = "Empleadas";
            empleadasToolStripMenuItem.Click += empleadasToolStripMenuItem_Click;
            // 
            // ventaStripMenuItem
            // 
            ventaStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { venderToolStripMenuItem, inventarioToolStripMenuItem });
            ventaStripMenuItem.Name = "ventaStripMenuItem";
            ventaStripMenuItem.Size = new Size(60, 24);
            ventaStripMenuItem.Text = "Venta";
            // 
            // venderToolStripMenuItem
            // 
            venderToolStripMenuItem.Name = "venderToolStripMenuItem";
            venderToolStripMenuItem.Size = new Size(224, 26);
            venderToolStripMenuItem.Text = "Vender";
            venderToolStripMenuItem.Click += venderToolStripMenuItem_Click;
            // 
            // inventarioToolStripMenuItem
            // 
            inventarioToolStripMenuItem.Name = "inventarioToolStripMenuItem";
            inventarioToolStripMenuItem.Size = new Size(224, 26);
            inventarioToolStripMenuItem.Text = "Gestionar stock";
            inventarioToolStripMenuItem.Click += inventarioToolStripMenuItem_Click;
            // 
            // gestionDeUsuariosToolStripMenuItem
            // 
            gestionDeUsuariosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { métricasToolStripMenuItem });
            gestionDeUsuariosToolStripMenuItem.Name = "gestionDeUsuariosToolStripMenuItem";
            gestionDeUsuariosToolStripMenuItem.Size = new Size(82, 24);
            gestionDeUsuariosToolStripMenuItem.Text = "Reportes";
            // 
            // métricasToolStripMenuItem
            // 
            métricasToolStripMenuItem.Name = "métricasToolStripMenuItem";
            métricasToolStripMenuItem.Size = new Size(148, 26);
            métricasToolStripMenuItem.Text = "Métricas";
            métricasToolStripMenuItem.Click += métricasToolStripMenuItem_Click;
            // 
            // gestiónDeToolStripMenuItem
            // 
            gestiónDeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { altaBajaModifUsuarioToolStripMenuItem, permisosToolStripMenuItem });
            gestiónDeToolStripMenuItem.Name = "gestiónDeToolStripMenuItem";
            gestiónDeToolStripMenuItem.Size = new Size(79, 24);
            gestiónDeToolStripMenuItem.Text = "Usuarios";
            // 
            // altaBajaModifUsuarioToolStripMenuItem
            // 
            altaBajaModifUsuarioToolStripMenuItem.Name = "altaBajaModifUsuarioToolStripMenuItem";
            altaBajaModifUsuarioToolStripMenuItem.Size = new Size(266, 26);
            altaBajaModifUsuarioToolStripMenuItem.Text = "Gestionar usuarios";
            altaBajaModifUsuarioToolStripMenuItem.Click += altaBajaModifUsuarioToolStripMenuItem_Click;
            // 
            // permisosToolStripMenuItem
            // 
            permisosToolStripMenuItem.Name = "permisosToolStripMenuItem";
            permisosToolStripMenuItem.Size = new Size(266, 26);
            permisosToolStripMenuItem.Text = "Gestionar roles y permisos";
            permisosToolStripMenuItem.Click += permisosToolStripMenuItem_Click;
            // 
            // gestiónDeBaseDeDatosToolStripMenuItem
            // 
            gestiónDeBaseDeDatosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { crearBackupToolStripMenuItem, restaurarSistemaToolStripMenuItem, consultarBitácoraToolStripMenuItem });
            gestiónDeBaseDeDatosToolStripMenuItem.Name = "gestiónDeBaseDeDatosToolStripMenuItem";
            gestiónDeBaseDeDatosToolStripMenuItem.Size = new Size(116, 24);
            gestiónDeBaseDeDatosToolStripMenuItem.Text = "Base de datos";
            // 
            // crearBackupToolStripMenuItem
            // 
            crearBackupToolStripMenuItem.Name = "crearBackupToolStripMenuItem";
            crearBackupToolStripMenuItem.Size = new Size(213, 26);
            crearBackupToolStripMenuItem.Text = "Crear backup";
            crearBackupToolStripMenuItem.Click += crearBackupToolStripMenuItem_Click;
            // 
            // restaurarSistemaToolStripMenuItem
            // 
            restaurarSistemaToolStripMenuItem.Name = "restaurarSistemaToolStripMenuItem";
            restaurarSistemaToolStripMenuItem.Size = new Size(213, 26);
            restaurarSistemaToolStripMenuItem.Text = "Restaurar sistema";
            restaurarSistemaToolStripMenuItem.Click += restaurarSistemaToolStripMenuItem_Click;
            // 
            // consultarBitácoraToolStripMenuItem
            // 
            consultarBitácoraToolStripMenuItem.Name = "consultarBitácoraToolStripMenuItem";
            consultarBitácoraToolStripMenuItem.Size = new Size(213, 26);
            consultarBitácoraToolStripMenuItem.Text = "Consultar bitácora";
            consultarBitácoraToolStripMenuItem.Click += consultarBitácoraToolStripMenuItem_Click;
            // 
            // FrmBienvenida
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 204, 204);
            BackgroundImage = L1_GUI.Properties.Resources.logob;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1422, 753);
            Controls.Add(menuStrip1);
            DoubleBuffered = true;
            MainMenuStrip = menuStrip1;
            Name = "FrmBienvenida";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bienvenida";
            FormClosed += FrmBienvenida_FormClosed;
            Load += FrmBienvenida_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem inicioToolStripMenuItem;
        private ToolStripMenuItem cerrarSesiónToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem carteraDeClientesToolStripMenuItem;
        private ToolStripMenuItem gestionDeTurnosToolStripMenuItem;
        private ToolStripMenuItem gestionarTurnosToolStripMenuItem;
        private ToolStripMenuItem recordatoriosToolStripMenuItem;
        private ToolStripMenuItem históricoDeTurnosToolStripMenuItem;
        private ToolStripMenuItem gestionDeCobrosToolStripMenuItem;
        private ToolStripMenuItem historialDeCobrosToolStripMenuItem;
        private ToolStripMenuItem gestionarDescuentosToolStripMenuItem;
        private ToolStripMenuItem gestionarDescuentosToolStripMenuItem1;
        private ToolStripMenuItem gestionDeUsuariosToolStripMenuItem;
        private ToolStripMenuItem métricasToolStripMenuItem;
        private ToolStripMenuItem gestiónDeToolStripMenuItem;
        private ToolStripMenuItem altaBajaModifUsuarioToolStripMenuItem;
        private ToolStripMenuItem permisosToolStripMenuItem;
        private ToolStripMenuItem gestiónDeBaseDeDatosToolStripMenuItem;
        private ToolStripMenuItem crearBackupToolStripMenuItem;
        private ToolStripMenuItem restaurarSistemaToolStripMenuItem;
        private ToolStripMenuItem consultarBitácoraToolStripMenuItem;
        private ToolStripMenuItem altaToolStripMenuItem;
        private ToolStripMenuItem serviciosToolStripMenuItem;
        private ToolStripMenuItem gestionarServiciosToolStripMenuItem;
        private ToolStripMenuItem empleadasToolStripMenuItem;
        private ToolStripMenuItem metodosDePagoToolStripMenuItem;
        private ToolStripMenuItem membresiasToolStripMenuItem;
        private ToolStripMenuItem cobrarMembresiaToolStripMenuItem;
        private ToolStripMenuItem combosToolStripMenuItem;
        private ToolStripMenuItem gestionarCombosToolStripMenuItem;
        private ToolStripMenuItem cToolStripMenuItem;
        private ToolStripMenuItem ventaStripMenuItem;
        private ToolStripMenuItem venderToolStripMenuItem;
        private ToolStripMenuItem inventarioToolStripMenuItem;
    }
}
