using miniPOS.Conexion;
using miniPOS.Utilidades;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace miniPOS.Vistas
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteConexion clienteConexion = new ClienteConexion();

        public FrmClientes()
        {
            InitializeComponent();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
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
            CargarClientes();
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

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Escribe el nombre del cliente", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            try
            {
                using (var con = new ConexionBD().ObtenerConexion())
                {
                    con.Open();
                    string sql = @"INSERT INTO Clientes (NombreCompleto, DUI, Telefono, Email) 
                                   VALUES (@nom, @dui, @tel, @email)";
                    var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@nom", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@dui", string.IsNullOrEmpty(txtDUI.Text) ? DBNull.Value : txtDUI.Text);
                    cmd.Parameters.AddWithValue("@tel", string.IsNullOrEmpty(txtTelefono.Text) ? DBNull.Value : txtTelefono.Text);
                    cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(txtEmail.Text) ? DBNull.Value : txtEmail.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("✓ Cliente guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarClientes();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Primero selecciona un cliente del grid", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var con = new ConexionBD().ObtenerConexion())
                {
                    con.Open();
                    string sql = @"UPDATE Clientes 
                                   SET NombreCompleto=@nom, DUI=@dui, Telefono=@tel, Email=@email 
                                   WHERE ClienteID=@id";
                    var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", int.Parse(txtId.Text));
                    cmd.Parameters.AddWithValue("@nom", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@dui", string.IsNullOrEmpty(txtDUI.Text) ? DBNull.Value : txtDUI.Text);
                    cmd.Parameters.AddWithValue("@tel", string.IsNullOrEmpty(txtTelefono.Text) ? DBNull.Value : txtTelefono.Text);
                    cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(txtEmail.Text) ? DBNull.Value : txtEmail.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("✓ Cliente actualizado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarClientes();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Primero selecciona un cliente del grid", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = MessageBox.Show("¿Eliminar este cliente?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                try
                {
                    using (var con = new ConexionBD().ObtenerConexion())
                    {
                        con.Open();
                        string sql = "DELETE FROM Clientes WHERE ClienteID=@id";
                        var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@id", int.Parse(txtId.Text));
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("✓ Cliente eliminado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarClientes();
                    Limpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvClientes.Rows[e.RowIndex];
                txtId.Text = row.Cells["ClienteID"].Value.ToString();
                txtNombre.Text = row.Cells["NombreCompleto"].Value.ToString();
                txtDUI.Text = row.Cells["DUI"].Value?.ToString();
                txtTelefono.Text = row.Cells["Telefono"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
            }
        }

        private void CargarClientes()
        {
            dgvClientes.DataSource = clienteConexion.Buscar("");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtDUI.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtNombre.Focus();
        }
    }
}