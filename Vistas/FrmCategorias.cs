using miniPOS.Conexion;
using miniPOS.Tablas;
using miniPOS.Utilidades;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace miniPOS.Vistas
{
    public partial class FrmCategorias : Form
    {
        private readonly CategoriaConexion categoriaConexion = new CategoriaConexion();

        public FrmCategorias()
        {
            InitializeComponent();
        }

        private void FrmCategorias_Load(object sender, EventArgs e)
        {
            // Aplicar estilo profesional a los botones
            EstiloBotones.AplicarEstilo(btnGuardar);
            EstiloBotones.AplicarEstilo(btnEditar);
            EstiloBotones.AplicarEstilo(btnEliminar);
            EstiloBotones.AplicarEstilo(btnLimpiar);

            // El ID no se puede editar (lo genera la BD)
            txtId.ReadOnly = true;

            // Aplicar patrón de líneas sutiles al fondo
            Bitmap pattern = CrearPatronLineas();
            this.BackgroundImage = pattern;
            this.BackgroundImageLayout = ImageLayout.Tile;

            // Cargar datos
            CargarDatos();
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

        private void CargarDatos()
        {
            try
            {
                dgvCategorias.DataSource = categoriaConexion.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Escribe un nombre para la categoría", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            try
            {
                var nuevaCategoria = new Categoria
                {
                    Nombre = txtNombre.Text,
                    Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text
                };

                if (categoriaConexion.Insertar(nuevaCategoria))
                {
                    MessageBox.Show("✓ Categoría guardada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                    Limpiar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Primero selecciona una categoría del grid", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Escribe un nombre para la categoría", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            try
            {
                var categoriaEditada = new Categoria
                {
                    CategoriaID = int.Parse(txtId.Text),
                    Nombre = txtNombre.Text,
                    Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text
                };

                if (categoriaConexion.Editar(categoriaEditada))
                {
                    MessageBox.Show("✓ Categoría actualizada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                    Limpiar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Primero selecciona una categoría del grid", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = MessageBox.Show($"¿Eliminar la categoría '{txtNombre.Text}'?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                try
                {
                    int id = int.Parse(txtId.Text);

                    if (categoriaConexion.Eliminar(id))
                    {
                        MessageBox.Show("✓ Categoría eliminada correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarDatos();
                        Limpiar();
                    }
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("REFERENCE constraint") || ex.Message.Contains("FK_Producto_Categoria"))
                    {
                        MessageBox.Show("No se puede eliminar esta categoría porque tiene productos asociados.\n\nPrimero elimina o reasigna los productos de esta categoría.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar: " + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvCategorias.Rows[e.RowIndex];
                txtId.Text = row.Cells["CategoriaID"].Value.ToString();
                txtNombre.Text = row.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = row.Cells["Descripcion"].Value?.ToString();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtNombre.Focus();
        }
    }
}