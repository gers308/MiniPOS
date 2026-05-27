namespace miniPOS.Vistas
{
    partial class FrmUsuarios
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ==================== PANEL PRINCIPAL ====================
            this.tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.panelFormulario = new System.Windows.Forms.Panel();
            this.panelGrid = new System.Windows.Forms.Panel();

            // ==================== CONTROLES DEL PANEL FORMULARIO ====================
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.lblRol = new System.Windows.Forms.Label();
            this.cboRol = new System.Windows.Forms.ComboBox();
            this.lblInfo = new System.Windows.Forms.Label();

            // ==================== PANEL BOTONES ====================
            this.panelBotones = new System.Windows.Forms.Panel();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();

            // ==================== DATAGRIDVIEW ====================
            this.dgvUsuarios = new System.Windows.Forms.DataGridView();

            this.tableLayoutPanel.SuspendLayout();
            this.panelFormulario.SuspendLayout();
            this.panelBotones.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            this.SuspendLayout();

            // ==================== TABLE LAYOUT PANEL ====================
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel.RowCount = 1;
            this.tableLayoutPanel.ColumnCount = 2;
            this.tableLayoutPanel.ColumnStyles.Clear();
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 320F));  // Columna formulario
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));   // Columna grid (expansible)
            this.tableLayoutPanel.Controls.Add(this.panelFormulario, 0, 0);
            this.tableLayoutPanel.Controls.Add(this.panelGrid, 1, 0);

            // ==================== PANEL FORMULARIO ====================
            this.panelFormulario.BackColor = System.Drawing.Color.White;
            this.panelFormulario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFormulario.Padding = new System.Windows.Forms.Padding(20);

            // lblInfo
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.lblInfo.Location = new System.Drawing.Point(20, 20);
            this.lblInfo.Text = "Modo: Creación";

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNombre.Location = new System.Drawing.Point(20, 60);
            this.lblNombre.Text = "Nombre Completo:";
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // txtNombre
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.Location = new System.Drawing.Point(20, 85);
            this.txtNombre.Size = new System.Drawing.Size(260, 25);

            // lblUser
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUser.Location = new System.Drawing.Point(20, 125);
            this.lblUser.Text = "Usuario:";
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // txtUser
            this.txtUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUser.Location = new System.Drawing.Point(20, 150);
            this.txtUser.Size = new System.Drawing.Size(260, 25);

            // lblPass
            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPass.Location = new System.Drawing.Point(20, 190);
            this.lblPass.Text = "Contraseña:";
            this.lblPass.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // txtPass
            this.txtPass.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPass.Location = new System.Drawing.Point(20, 215);
            this.txtPass.Size = new System.Drawing.Size(260, 25);
            this.txtPass.PasswordChar = '●';

            // lblRol
            this.lblRol.AutoSize = true;
            this.lblRol.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRol.Location = new System.Drawing.Point(20, 255);
            this.lblRol.Text = "Rol:";
            this.lblRol.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // cboRol
            this.cboRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRol.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboRol.Location = new System.Drawing.Point(20, 280);
            this.cboRol.Size = new System.Drawing.Size(260, 25);

            // ==================== PANEL BOTONES ====================
            this.panelBotones.BackColor = System.Drawing.Color.White;
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotones.Location = new System.Drawing.Point(20, 340);
            this.panelBotones.Padding = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.panelBotones.Size = new System.Drawing.Size(280, 120);

            // btnGuardar
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.Location = new System.Drawing.Point(0, 15);
            this.btnGuardar.Size = new System.Drawing.Size(260, 35);
            this.btnGuardar.Text = "💾 Guardar cambios";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            // btnEliminar
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.Location = new System.Drawing.Point(0, 60);
            this.btnEliminar.Size = new System.Drawing.Size(260, 35);
            this.btnEliminar.Text = "🗑️ Eliminar seleccionado";
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            // btnLimpiar
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.Location = new System.Drawing.Point(0, 105);
            this.btnLimpiar.Size = new System.Drawing.Size(260, 35);
            this.btnLimpiar.Text = "🧹 Limpiar / Nuevo";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            this.panelBotones.Controls.Add(this.btnGuardar);
            this.panelBotones.Controls.Add(this.btnEliminar);
            this.panelBotones.Controls.Add(this.btnLimpiar);

            this.panelFormulario.Controls.Add(this.lblInfo);
            this.panelFormulario.Controls.Add(this.lblNombre);
            this.panelFormulario.Controls.Add(this.txtNombre);
            this.panelFormulario.Controls.Add(this.lblUser);
            this.panelFormulario.Controls.Add(this.txtUser);
            this.panelFormulario.Controls.Add(this.lblPass);
            this.panelFormulario.Controls.Add(this.txtPass);
            this.panelFormulario.Controls.Add(this.lblRol);
            this.panelFormulario.Controls.Add(this.cboRol);
            this.panelFormulario.Controls.Add(this.panelBotones);

            // ==================== PANEL GRID ====================
            this.panelGrid.BackColor = System.Drawing.Color.White;
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Padding = new System.Windows.Forms.Padding(20);

            // dgvUsuarios
            this.dgvUsuarios.AllowUserToAddRows = false;
            this.dgvUsuarios.AllowUserToDeleteRows = false;
            this.dgvUsuarios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsuarios.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsuarios.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUsuarios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsuarios.ReadOnly = true;
            this.dgvUsuarios.RowHeadersVisible = false;
            this.dgvUsuarios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsuarios.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsuarios_CellDoubleClick);

            // Estilo de las cabeceras del grid
            this.dgvUsuarios.EnableHeadersVisualStyles = false;
            this.dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvUsuarios.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvUsuarios.ColumnHeadersHeight = 35;

            // Estilo de las filas del grid
            this.dgvUsuarios.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvUsuarios.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.dgvUsuarios.RowTemplate.Height = 30;
            this.dgvUsuarios.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 248, 248);

            this.panelGrid.Controls.Add(this.dgvUsuarios);

            // ==================== FORMULARIO PRINCIPAL ====================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.ClientSize = new System.Drawing.Size(1000, 550);
            this.Controls.Add(this.tableLayoutPanel);
            this.Name = "FrmUsuarios";
            this.Text = "👥 Gestión de Usuarios";
            this.Load += new System.EventHandler(this.FrmUsuarios_Load);

            this.tableLayoutPanel.ResumeLayout(false);
            this.panelFormulario.ResumeLayout(false);
            this.panelFormulario.PerformLayout();
            this.panelBotones.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
            this.ResumeLayout(false);
        }

        // ==================== DECLARACIÓN DE CONTROLES ====================
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private System.Windows.Forms.Panel panelFormulario;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cboRol;
        private System.Windows.Forms.Panel panelBotones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.DataGridView dgvUsuarios;
    }
}