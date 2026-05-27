using miniPOS.Logica;
using miniPOS.Tablas;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace miniPOS.Vistas
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioLogica _usuarioLogica;
        public Usuario? UsuarioAutenticado { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();
            _usuarioLogica = new UsuarioLogica();

            // Activar pintura personalizada para el gradiente
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            // ==================== GRADIENTE DE FONDO ====================
            this.Paint += (s, ev) =>
            {
                Rectangle rect = this.ClientRectangle;
                using (LinearGradientBrush brush = new LinearGradientBrush(rect,
                    Color.FromArgb(44, 62, 80),   // Color arriba (gris azulado oscuro)
                    Color.FromArgb(236, 240, 241), // Color abajo (gris claro)
                    LinearGradientMode.Vertical))
                {
                    ev.Graphics.FillRectangle(brush, rect);
                }
            };

            // Panel superior
            panelTop.BackColor = Color.FromArgb(44, 62, 80);

            // ==================== LABELS CON FONDO TRANSPARENTE ====================
            lblUsuario.BackColor = Color.Transparent;
            lblPassword.BackColor = Color.Transparent;

            // ==================== BOTÓN INGRESAR ====================
            btnIngresar.BackColor = Color.FromArgb(46, 204, 113);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIngresar.Cursor = Cursors.Hand;

            // ==================== BOTÓN CANCELAR ====================
            btnCancelar.BackColor = Color.FromArgb(149, 165, 166);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancelar.Cursor = Cursors.Hand;

            // ==================== EFECTO HOVER (Pasar el mouse) ====================
            btnIngresar.MouseEnter += (s, ev) => btnIngresar.BackColor = ControlPaint.Light(Color.FromArgb(46, 204, 113), 0.7f);
            btnIngresar.MouseLeave += (s, ev) => btnIngresar.BackColor = Color.FromArgb(46, 204, 113);

            btnCancelar.MouseEnter += (s, ev) => btnCancelar.BackColor = ControlPaint.Light(Color.FromArgb(149, 165, 166), 0.7f);
            btnCancelar.MouseLeave += (s, ev) => btnCancelar.BackColor = Color.FromArgb(149, 165, 166);
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string txtUser = txtUsuario.Text.Trim();
            string txtPass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(txtUser) || string.IsNullOrEmpty(txtPass))
            {
                MessageBox.Show("Por favor, ingrese sus credenciales completas.", "Campos Vacíos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Usuario? usuario = _usuarioLogica.Autenticar(txtUser, txtPass);

            if (usuario != null)
            {
                UsuarioAutenticado = usuario;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos. Intente de nuevo.", "Acceso Denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}