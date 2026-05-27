using miniPOS.Conexion;
using miniPOS.Logica;
using miniPOS.Tablas;
using miniPOS.Utilidades;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace miniPOS.Vistas
{
    public partial class FrmUsuarios : Form
    {
        private readonly UsuarioConexion _usuarioConn = new UsuarioConexion();
        private readonly UsuarioLogica _usuarioLogica = new UsuarioLogica();
        private readonly Usuario _sesionActual;

        private bool esEdicion = false;
        private int idSeleccionado = 0;

        public FrmUsuarios(Usuario usuarioLogueado)
        {
            InitializeComponent();
            _sesionActual = usuarioLogueado;
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            // Aplicar estilo a los botones
            EstiloBotones.AplicarEstilo(btnGuardar);
            EstiloBotones.AplicarEstilo(btnEliminar);
            EstiloBotones.AplicarEstilo(btnLimpiar);

            // Aplicar patrón de líneas sutiles al fondo
            Bitmap pattern = CrearPatronLineas();
            this.BackgroundImage = pattern;
            this.BackgroundImageLayout = ImageLayout.Tile;

            // Configurar formulario
            ConfigurarFormulario();
            ListarUsuarios();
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

        private void ConfigurarFormulario()
        {
            cboRol.Items.Clear();
            cboRol.Items.AddRange(new string[] { "Administrador", "Cajero" });
            cboRol.SelectedIndex = 1;
        }

        private void ListarUsuarios()
        {
            dgvUsuarios.DataSource = _usuarioConn.Listar();
            if (dgvUsuarios.Columns.Contains("Password"))
                dgvUsuarios.Columns["Password"].Visible = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtUser.Text))
            {
                MessageBox.Show("Nombre y Usuario son obligatorios.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Usuario usuario = new Usuario
            {
                UsuarioID = idSeleccionado,
                NombreCompleto = txtNombre.Text.Trim(),
                Username = txtUser.Text.Trim(),
                Rol = cboRol.SelectedItem.ToString()!
            };

            if (!esEdicion)
            {
                if (string.IsNullOrWhiteSpace(txtPass.Text))
                {
                    MessageBox.Show("La contraseña es obligatoria para nuevos usuarios.");
                    return;
                }

                if (_usuarioConn.Insertar(usuario, txtPass.Text.Trim()))
                {
                    MessageBox.Show("✓ Usuario creado con éxito.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarYRefrescar();
                }
            }
            else
            {
                if (_usuarioConn.Editar(usuario, txtPass.Text.Trim()))
                {
                    MessageBox.Show("✓ Usuario actualizado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarYRefrescar();
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null) return;

            int idEliminar = (int)dgvUsuarios.CurrentRow.Cells["UsuarioID"].Value;
            string nombre = dgvUsuarios.CurrentRow.Cells["NombreCompleto"].Value.ToString()!;

            var confirm = MessageBox.Show($"¿Desea eliminar a {nombre}?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (_usuarioLogica.EliminarUsuario(idEliminar, _sesionActual.UsuarioID, out string error))
                {
                    MessageBox.Show("✓ Usuario eliminado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ListarUsuarios();
                }
                else
                {
                    MessageBox.Show(error, "Restricción de Seguridad",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvUsuarios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                esEdicion = true;
                idSeleccionado = (int)dgvUsuarios.Rows[e.RowIndex].Cells["UsuarioID"].Value;
                txtNombre.Text = dgvUsuarios.Rows[e.RowIndex].Cells["NombreCompleto"].Value.ToString();
                txtUser.Text = dgvUsuarios.Rows[e.RowIndex].Cells["Username"].Value.ToString();
                cboRol.SelectedItem = dgvUsuarios.Rows[e.RowIndex].Cells["Rol"].Value.ToString();

                txtPass.Enabled = true;
                lblInfo.Text = "✏️ Modo edición";
                lblInfo.ForeColor = Color.FromArgb(231, 76, 60);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarYRefrescar();
        }

        private void LimpiarYRefrescar()
        {
            esEdicion = false;
            idSeleccionado = 0;
            txtNombre.Clear();
            txtUser.Clear();
            txtPass.Clear();
            txtPass.Enabled = true;
            cboRol.SelectedIndex = 1;
            lblInfo.Text = "➕ Modo: Creación";
            lblInfo.ForeColor = Color.FromArgb(46, 204, 113);
            ListarUsuarios();
        }
    }
}