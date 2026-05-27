using miniPOS.Conexion;
using miniPOS.Utilidades;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace miniPOS.Vistas
{
    public partial class FrmProductos : Form
    {
        private readonly ProductoConexion productoConexion = new ProductoConexion();

        public FrmProductos()
        {
            InitializeComponent();
        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {
            // Aplicar estilo profesional a los botones
            EstiloBotones.AplicarEstilo(btnNuevo);
            EstiloBotones.AplicarEstilo(btnEditar);
            EstiloBotones.AplicarEstilo(btnEliminar);
            EstiloBotones.AplicarEstilo(btnBuscar);

            // Aplicar patrón de líneas sutiles al fondo
            Bitmap pattern = CrearPatronLineas();
            this.BackgroundImage = pattern;
            this.BackgroundImageLayout = ImageLayout.Tile;

            // Cargar productos
            CargarProductos();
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

        private void CargarProductos()
        {
            dgvProductos.DataSource = productoConexion.ListarProductos();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FrmProductoForm frm = new FrmProductoForm();
            frm.FormClosed += (s, ev) => CargarProductos();
            frm.ShowDialog();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["ProductoID"].Value);
            FrmProductoForm frm = new FrmProductoForm(id);
            frm.FormClosed += (s, ev) => CargarProductos();
            frm.ShowDialog();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;

            var r = MessageBox.Show("¿Eliminar este producto?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["ProductoID"].Value);
                productoConexion.Eliminar(id);
                CargarProductos();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();
            DataTable dt = productoConexion.ListarProductos();

            if (!string.IsNullOrEmpty(filtro))
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"Nombre LIKE '%{filtro}%' OR Codigo LIKE '%{filtro}%'";
                dgvProductos.DataSource = dv.ToTable();
            }
            else
            {
                dgvProductos.DataSource = dt;
            }
        }
    }
}