using miniPOS.Tablas;
using miniPOS.Vistas;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace miniPOS
{
    public partial class FrmInicio : Form
    {
        // Variable que guarda el usuario que inició sesión
        private readonly Usuario _usuarioSesion;

        // Constructor - recibe el usuario autenticado desde el Login
        public FrmInicio(Usuario usuario)
        {
            InitializeComponent();
            _usuarioSesion = usuario;
        }

        // Evento Load - se ejecuta cuando el formulario se abre
        private void Form1_Load(object sender, EventArgs e)
        {
            // MAXIMIZAR EL FORMULARIO PRINCIPAL (ocupa toda la pantalla)
            this.WindowState = FormWindowState.Maximized;

            // Mostrar el nombre del usuario y su rol en el panel título
            lblUsuario.Text = $"👤 {_usuarioSesion.NombreCompleto} ({_usuarioSesion.Rol})";

            // ==================== PATRÓN DE LÍNEAS SUTILES ====================
            // Aplicar patrón de fondo al área MDI
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is MdiClient)
                {
                    // Crear un patrón de 20x20 píxeles
                    Bitmap pattern = new Bitmap(20, 20);
                    using (Graphics g = Graphics.FromImage(pattern))
                    {
                        // Fondo base (gris muy suave)
                        g.Clear(Color.FromArgb(245, 248, 250));

                        // Dibujar líneas diagonales sutiles
                        using (Pen pen = new Pen(Color.FromArgb(220, 235, 250), 1))
                        {
                            // Línea diagonal principal
                            g.DrawLine(pen, 0, 0, 20, 20);

                            // Líneas diagonales secundarias
                            g.DrawLine(pen, 10, 0, 20, 10);
                            g.DrawLine(pen, 0, 10, 10, 20);
                        }
                    }

                    // Aplicar el patrón como fondo
                    ctrl.BackgroundImage = pattern;
                    ctrl.BackgroundImageLayout = ImageLayout.Tile;

                    // También puedes usar un gradiente si prefieres
                    // ctrl.Paint += (s, ev) =>
                    // {
                    //     Rectangle rect = ctrl.ClientRectangle;
                    //     using (LinearGradientBrush brush = new LinearGradientBrush(rect,
                    //         Color.FromArgb(245, 248, 250), Color.FromArgb(235, 240, 245), LinearGradientMode.Vertical))
                    //     {
                    //         ev.Graphics.FillRectangle(brush, rect);
                    //     }
                    // };
                    break;
                }
            }

            // Aplicar permisos según el rol
            AplicarPermisosPorRol();
        }

        // Método que oculta opciones del menú según el rol del usuario
        private void AplicarPermisosPorRol()
        {
            if (_usuarioSesion.Rol == "Cajero")
            {
                mantenimientoToolStripMenuItem.Visible = false;
                reportesToolStripMenuItem.Visible = false;
            }
        }

        // Menú Archivo → Salir: cierra la aplicación
        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Mantenimiento → Categorías (maximizado)
        private void categoríasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCategorias frm = new FrmCategorias();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        // Mantenimiento → Productos (maximizado)
        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmProductos frm = new FrmProductos();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        // Mantenimiento → Clientes (maximizado)
        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmClientes frm = new FrmClientes();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        // Procesos → Nueva Venta (maximizado)
        private void nuevaVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmNuevaVenta frm = new FrmNuevaVenta();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        // Reportes → Ventas por Día (maximizado)
        private void ventasPorDiaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTicket frm = new FrmTicket();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        // Mantenimiento → Usuarios (maximizado)
        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmUsuarios frm = new FrmUsuarios(_usuarioSesion);
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        // Reportes → Historial de Ventas (maximizado)
        private void historialVentasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmHistorialVentas frm = new FrmHistorialVentas();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }
    }
}