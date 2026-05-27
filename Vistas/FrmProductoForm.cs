using miniPOS.Conexion;
using miniPOS.Tablas;
using miniPOS.Utilidades;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace miniPOS.Vistas
{
    public partial class FrmProductoForm : Form
    {
        private readonly ProductoConexion productoConexion = new ProductoConexion();
        private int? productoIdEditar = null;

        public FrmProductoForm(int? id = null)
        {
            InitializeComponent();
            productoIdEditar = id;
        }

        private void FrmProductoForm_Load(object sender, EventArgs e)
        {
            // Aplicar estilo moderno a los botones
            EstiloBotones.AplicarEstilo(btnGuardar);
            EstiloBotones.AplicarEstilo(btnCancelar);

            // Aplicar patrón de líneas sutiles al fondo
            Bitmap pattern = CrearPatronLineas();
            this.BackgroundImage = pattern;
            this.BackgroundImageLayout = ImageLayout.Tile;

            // Cargar categorías en el ComboBox
            CargarCategorias();

            if (productoIdEditar.HasValue)
            {
                CargarProducto(productoIdEditar.Value);
                this.Text = "✏️ Editar Producto";
            }
            else
            {
                this.Text = "➕ Nuevo Producto";
            }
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

        private void CargarCategorias()
        {
            using (var con = new ConexionBD().ObtenerConexion())
            {
                string sql = "SELECT CategoriaID, Nombre FROM Categorias";
                var adapter = new Microsoft.Data.SqlClient.SqlDataAdapter(sql, con);
                var dt = new DataTable();
                adapter.Fill(dt);
                cboCategoria.DataSource = dt;
                cboCategoria.DisplayMember = "Nombre";
                cboCategoria.ValueMember = "CategoriaID";
            }
        }

        private void CargarProducto(int id)
        {
            using (var con = new ConexionBD().ObtenerConexion())
            {
                string sql = "SELECT * FROM Productos WHERE ProductoID=@id";
                var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                var dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtCodigo.Text = dr["Codigo"].ToString();
                    txtNombre.Text = dr["Nombre"].ToString();
                    txtPrecioCompra.Text = dr["PrecioCompra"].ToString();
                    txtPrecioVenta.Text = dr["PrecioVenta"].ToString();
                    txtStock.Text = dr["Stock"].ToString();
                    cboCategoria.SelectedValue = dr["CategoriaID"];
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var producto = new Producto
                {
                    Codigo = txtCodigo.Text,
                    Nombre = txtNombre.Text,
                    PrecioCompra = decimal.Parse(txtPrecioCompra.Text),
                    PrecioVenta = decimal.Parse(txtPrecioVenta.Text),
                    Stock = int.Parse(txtStock.Text),
                    CategoriaID = Convert.ToInt32(cboCategoria.SelectedValue)
                };

                if (productoIdEditar.HasValue)
                {
                    producto.ProductoID = productoIdEditar.Value;
                    productoConexion.Editar(producto);
                    MessageBox.Show("✓ Producto actualizado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    productoConexion.Insertar(producto);
                    MessageBox.Show("✓ Producto guardado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}