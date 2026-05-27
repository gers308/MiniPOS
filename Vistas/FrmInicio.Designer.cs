namespace miniPOS
{
    partial class FrmInicio
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ==================== PANEL TÍTULO ====================
            this.panelTitulo = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();

            // ==================== MENU STRIP ====================
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();

            // Items del menú
            this.archivoToolStripMenuItem = new FontAwesome.Sharp.IconMenuItem();
            this.salirToolStripMenuItem = new FontAwesome.Sharp.IconMenuItem();
            this.mantenimientoToolStripMenuItem = new FontAwesome.Sharp.IconMenuItem();
            this.categoriasToolStripMenuItem = new FontAwesome.Sharp.IconMenuItem();
            this.productosToolStripMenuItem = new FontAwesome.Sharp.IconMenuItem();
            this.clientesToolStripMenuItem = new FontAwesome.Sharp.IconMenuItem();
            this.usuariosToolStripMenuItem = new FontAwesome.Sharp.IconMenuItem();
            this.procesosToolStripMenuItem = new FontAwesome.Sharp.IconMenuItem();
            this.nuevaVentaToolStripMenuItem = new FontAwesome.Sharp.IconMenuItem();
            this.reportesToolStripMenuItem = new FontAwesome.Sharp.IconMenuItem();
            this.ventasPorDiaToolStripMenuItem = new FontAwesome.Sharp.IconMenuItem();
            this.historialVentasToolStripMenuItem = new FontAwesome.Sharp.IconMenuItem();

            this.panelTitulo.SuspendLayout();
            this.SuspendLayout();

            // ==================== PANEL TÍTULO ====================
            this.panelTitulo.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.panelTitulo.Controls.Add(this.lblTitulo);
            this.panelTitulo.Controls.Add(this.lblUsuario);
            this.panelTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitulo.Location = new System.Drawing.Point(0, 0);
            this.panelTitulo.Name = "panelTitulo";
            this.panelTitulo.Size = new System.Drawing.Size(900, 70);
            this.panelTitulo.TabIndex = 0;

            // lblTitulo (izquierda)
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 18);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(320, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "🛒 MiniPOS - Sistema de Ventas";

            // lblUsuario (derecha)
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(200, 200, 200);
            this.lblUsuario.Location = new System.Drawing.Point(720, 25);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(150, 19);
            this.lblUsuario.TabIndex = 1;
            this.lblUsuario.Text = "👤 Usuario:";
            this.lblUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // ==================== MENU STRIP ====================
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.archivoToolStripMenuItem,
                this.mantenimientoToolStripMenuItem,
                this.procesosToolStripMenuItem,
                this.reportesToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 70);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(900, 45);
            this.menuStrip1.TabIndex = 1;

            // ==================== ARCHIVO ====================
            this.archivoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.salirToolStripMenuItem });
            this.archivoToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.archivoToolStripMenuItem.IconChar = FontAwesome.Sharp.IconChar.File;
            this.archivoToolStripMenuItem.IconColor = System.Drawing.Color.White;
            this.archivoToolStripMenuItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            this.archivoToolStripMenuItem.Size = new System.Drawing.Size(80, 41);
            this.archivoToolStripMenuItem.Text = "Archivo";

            this.salirToolStripMenuItem.IconChar = FontAwesome.Sharp.IconChar.SignOutAlt;
            this.salirToolStripMenuItem.IconColor = System.Drawing.Color.Black;
            this.salirToolStripMenuItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(100, 22);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);

            // ==================== MANTENIMIENTO ====================
            this.mantenimientoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.categoriasToolStripMenuItem,
                this.productosToolStripMenuItem,
                this.clientesToolStripMenuItem,
                this.usuariosToolStripMenuItem});
            this.mantenimientoToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.mantenimientoToolStripMenuItem.IconChar = FontAwesome.Sharp.IconChar.Tools;
            this.mantenimientoToolStripMenuItem.IconColor = System.Drawing.Color.White;
            this.mantenimientoToolStripMenuItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.mantenimientoToolStripMenuItem.Name = "mantenimientoToolStripMenuItem";
            this.mantenimientoToolStripMenuItem.Size = new System.Drawing.Size(120, 41);
            this.mantenimientoToolStripMenuItem.Text = "Mantenimiento";

            this.categoriasToolStripMenuItem.IconChar = FontAwesome.Sharp.IconChar.ListSquares;
            this.categoriasToolStripMenuItem.IconColor = System.Drawing.Color.Black;
            this.categoriasToolStripMenuItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.categoriasToolStripMenuItem.Name = "categoriasToolStripMenuItem";
            this.categoriasToolStripMenuItem.Size = new System.Drawing.Size(130, 22);
            this.categoriasToolStripMenuItem.Text = "Categorías";
            this.categoriasToolStripMenuItem.Click += new System.EventHandler(this.categoríasToolStripMenuItem_Click);

            this.productosToolStripMenuItem.IconChar = FontAwesome.Sharp.IconChar.Box;
            this.productosToolStripMenuItem.IconColor = System.Drawing.Color.Black;
            this.productosToolStripMenuItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.productosToolStripMenuItem.Name = "productosToolStripMenuItem";
            this.productosToolStripMenuItem.Size = new System.Drawing.Size(130, 22);
            this.productosToolStripMenuItem.Text = "Productos";
            this.productosToolStripMenuItem.Click += new System.EventHandler(this.productosToolStripMenuItem_Click);

            this.clientesToolStripMenuItem.IconChar = FontAwesome.Sharp.IconChar.Users;
            this.clientesToolStripMenuItem.IconColor = System.Drawing.Color.Black;
            this.clientesToolStripMenuItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            this.clientesToolStripMenuItem.Size = new System.Drawing.Size(130, 22);
            this.clientesToolStripMenuItem.Text = "Clientes";
            this.clientesToolStripMenuItem.Click += new System.EventHandler(this.clientesToolStripMenuItem_Click);

            this.usuariosToolStripMenuItem.IconChar = FontAwesome.Sharp.IconChar.UserCog;
            this.usuariosToolStripMenuItem.IconColor = System.Drawing.Color.Black;
            this.usuariosToolStripMenuItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.usuariosToolStripMenuItem.Name = "usuariosToolStripMenuItem";
            this.usuariosToolStripMenuItem.Size = new System.Drawing.Size(130, 22);
            this.usuariosToolStripMenuItem.Text = "Usuarios";
            this.usuariosToolStripMenuItem.Click += new System.EventHandler(this.usuariosToolStripMenuItem_Click);

            // ==================== PROCESOS ====================
            this.procesosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.nuevaVentaToolStripMenuItem });
            this.procesosToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.procesosToolStripMenuItem.IconChar = FontAwesome.Sharp.IconChar.Cogs;
            this.procesosToolStripMenuItem.IconColor = System.Drawing.Color.White;
            this.procesosToolStripMenuItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.procesosToolStripMenuItem.Name = "procesosToolStripMenuItem";
            this.procesosToolStripMenuItem.Size = new System.Drawing.Size(90, 41);
            this.procesosToolStripMenuItem.Text = "Procesos";

            this.nuevaVentaToolStripMenuItem.IconChar = FontAwesome.Sharp.IconChar.CartShopping;
            this.nuevaVentaToolStripMenuItem.IconColor = System.Drawing.Color.Black;
            this.nuevaVentaToolStripMenuItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.nuevaVentaToolStripMenuItem.Name = "nuevaVentaToolStripMenuItem";
            this.nuevaVentaToolStripMenuItem.Size = new System.Drawing.Size(140, 22);
            this.nuevaVentaToolStripMenuItem.Text = "Nueva Venta";
            this.nuevaVentaToolStripMenuItem.Click += new System.EventHandler(this.nuevaVentaToolStripMenuItem_Click);

            // ==================== REPORTES ====================
            this.reportesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.ventasPorDiaToolStripMenuItem,
                this.historialVentasToolStripMenuItem});
            this.reportesToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.reportesToolStripMenuItem.IconChar = FontAwesome.Sharp.IconChar.BarChart;
            this.reportesToolStripMenuItem.IconColor = System.Drawing.Color.White;
            this.reportesToolStripMenuItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.reportesToolStripMenuItem.Name = "reportesToolStripMenuItem";
            this.reportesToolStripMenuItem.Size = new System.Drawing.Size(90, 41);
            this.reportesToolStripMenuItem.Text = "Reportes";

            this.ventasPorDiaToolStripMenuItem.IconChar = FontAwesome.Sharp.IconChar.CalendarDay;
            this.ventasPorDiaToolStripMenuItem.IconColor = System.Drawing.Color.Black;
            this.ventasPorDiaToolStripMenuItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ventasPorDiaToolStripMenuItem.Name = "ventasPorDiaToolStripMenuItem";
            this.ventasPorDiaToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.ventasPorDiaToolStripMenuItem.Text = "Ventas por Día";
            this.ventasPorDiaToolStripMenuItem.Click += new System.EventHandler(this.ventasPorDiaToolStripMenuItem_Click);

            this.historialVentasToolStripMenuItem.IconChar = FontAwesome.Sharp.IconChar.History;
            this.historialVentasToolStripMenuItem.IconColor = System.Drawing.Color.Black;
            this.historialVentasToolStripMenuItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.historialVentasToolStripMenuItem.Name = "historialVentasToolStripMenuItem";
            this.historialVentasToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.historialVentasToolStripMenuItem.Text = "Historial de Ventas";
            this.historialVentasToolStripMenuItem.Click += new System.EventHandler(this.historialVentasToolStripMenuItem_Click);

            // ==================== FORMULARIO PRINCIPAL ====================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.panelTitulo);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmInicio";
            this.Text = "Mini POS - Sistema de Ventas";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);

            this.panelTitulo.ResumeLayout(false);
            this.panelTitulo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // ==================== DECLARACIÓN DE CONTROLES ====================
        private System.Windows.Forms.Panel panelTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.MenuStrip menuStrip1;

        private FontAwesome.Sharp.IconMenuItem archivoToolStripMenuItem;
        private FontAwesome.Sharp.IconMenuItem salirToolStripMenuItem;
        private FontAwesome.Sharp.IconMenuItem mantenimientoToolStripMenuItem;
        private FontAwesome.Sharp.IconMenuItem categoriasToolStripMenuItem;
        private FontAwesome.Sharp.IconMenuItem productosToolStripMenuItem;
        private FontAwesome.Sharp.IconMenuItem clientesToolStripMenuItem;
        private FontAwesome.Sharp.IconMenuItem usuariosToolStripMenuItem;
        private FontAwesome.Sharp.IconMenuItem procesosToolStripMenuItem;
        private FontAwesome.Sharp.IconMenuItem nuevaVentaToolStripMenuItem;
        private FontAwesome.Sharp.IconMenuItem reportesToolStripMenuItem;
        private FontAwesome.Sharp.IconMenuItem ventasPorDiaToolStripMenuItem;
        private FontAwesome.Sharp.IconMenuItem historialVentasToolStripMenuItem;
    }
}