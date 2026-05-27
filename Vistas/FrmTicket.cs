using miniPOS.Conexion;
using miniPOS.Utilidades;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace miniPOS.Vistas
{
    public partial class FrmTicket : Form
    {
        private readonly ConexionBD conexion = new ConexionBD();

        public FrmTicket()
        {
            InitializeComponent();
        }

        private void FrmTicket_Load(object sender, EventArgs e)
        {
            // Aplicar estilo al botón
            EstiloBotones.AplicarEstilo(btnConsultar);

            // Aplicar patrón de líneas sutiles al fondo
            Bitmap pattern = CrearPatronLineas();
            this.BackgroundImage = pattern;
            this.BackgroundImageLayout = ImageLayout.Tile;

            // Fecha actual
            dtpFecha.Value = DateTime.Now;

            // Cargar ventas del día actual
            CargarVentas();
        }

        // Método para crear el patrón de líneas sutiles
        private Bitmap CrearPatronLineas()
        {
            Bitmap pattern = new Bitmap(30, 30);
            using (Graphics g = Graphics.FromImage(pattern))
            {
                g.Clear(Color.FromArgb(236, 240, 241));
                using (Pen pen = new Pen(Color.FromArgb(220, 230, 240), 1))
                {
                    g.DrawLine(pen, 0, 0, 30, 30);
                    g.DrawLine(pen, 15, 0, 30, 15);
                    g.DrawLine(pen, 0, 15, 15, 30);
                }
            }
            return pattern;
        }

        private void CargarVentas()
        {
            using (var con = conexion.ObtenerConexion())
            {
                string sql = @"SELECT v.VentaID, v.Fecha, c.NombreCompleto AS Cliente, 
                                      v.Subtotal, v.Impuesto, v.Descuento, v.Total
                               FROM Ventas v
                               INNER JOIN Clientes c ON v.ClienteID = c.ClienteID
                               WHERE CAST(v.Fecha AS DATE) = @fecha
                               ORDER BY v.Fecha DESC";

                var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value.Date);

                var adapter = new Microsoft.Data.SqlClient.SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                dgvVentas.DataSource = dt;
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            CargarVentas();
        }
    }
}