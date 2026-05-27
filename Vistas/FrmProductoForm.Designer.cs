namespace miniPOS.Vistas
{
    partial class FrmProductoForm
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
            this.panelDatos = new System.Windows.Forms.Panel();
            this.panelBotones = new System.Windows.Forms.Panel();

            // ==================== CONTROLES DEL PANEL DATOS ====================
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblPrecioCompra = new System.Windows.Forms.Label();
            this.txtPrecioCompra = new System.Windows.Forms.TextBox();
            this.lblPrecioVenta = new System.Windows.Forms.Label();
            this.txtPrecioVenta = new System.Windows.Forms.TextBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cboCategoria = new System.Windows.Forms.ComboBox();

            // ==================== CONTROLES DEL PANEL BOTONES ====================
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();

            this.tableLayoutPanel.SuspendLayout();
            this.panelDatos.SuspendLayout();
            this.panelBotones.SuspendLayout();
            this.SuspendLayout();

            // ==================== TABLE LAYOUT PANEL ====================
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel.RowCount = 2;
            this.tableLayoutPanel.ColumnCount = 1;
            this.tableLayoutPanel.RowStyles.Clear();
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));  // Fila de datos (expansible)
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));   // Fila de botones
            this.tableLayoutPanel.Controls.Add(this.panelDatos, 0, 0);
            this.tableLayoutPanel.Controls.Add(this.panelBotones, 0, 1);

            // ==================== PANEL DATOS ====================
            this.panelDatos.BackColor = System.Drawing.Color.White;
            this.panelDatos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDatos.Padding = new System.Windows.Forms.Padding(30, 20, 30, 20);

            // lblCodigo
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCodigo.Location = new System.Drawing.Point(30, 30);
            this.lblCodigo.Text = "Código:";
            this.lblCodigo.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // txtCodigo
            this.txtCodigo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCodigo.Location = new System.Drawing.Point(150, 25);
            this.txtCodigo.Size = new System.Drawing.Size(250, 27);

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNombre.Location = new System.Drawing.Point(30, 75);
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // txtNombre
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNombre.Location = new System.Drawing.Point(150, 70);
            this.txtNombre.Size = new System.Drawing.Size(400, 27);

            // lblPrecioCompra
            this.lblPrecioCompra.AutoSize = true;
            this.lblPrecioCompra.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPrecioCompra.Location = new System.Drawing.Point(30, 120);
            this.lblPrecioCompra.Text = "Precio Compra:";
            this.lblPrecioCompra.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // txtPrecioCompra
            this.txtPrecioCompra.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPrecioCompra.Location = new System.Drawing.Point(180, 115);
            this.txtPrecioCompra.Size = new System.Drawing.Size(150, 27);

            // lblPrecioVenta
            this.lblPrecioVenta.AutoSize = true;
            this.lblPrecioVenta.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPrecioVenta.Location = new System.Drawing.Point(30, 165);
            this.lblPrecioVenta.Text = "Precio Venta:";
            this.lblPrecioVenta.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // txtPrecioVenta
            this.txtPrecioVenta.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPrecioVenta.Location = new System.Drawing.Point(180, 160);
            this.txtPrecioVenta.Size = new System.Drawing.Size(150, 27);

            // lblStock
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStock.Location = new System.Drawing.Point(30, 210);
            this.lblStock.Text = "Stock:";
            this.lblStock.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // txtStock
            this.txtStock.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtStock.Location = new System.Drawing.Point(180, 205);
            this.txtStock.Size = new System.Drawing.Size(150, 27);

            // lblCategoria
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCategoria.Location = new System.Drawing.Point(30, 255);
            this.lblCategoria.Text = "Categoría:";
            this.lblCategoria.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // cboCategoria
            this.cboCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategoria.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboCategoria.Location = new System.Drawing.Point(150, 250);
            this.cboCategoria.Size = new System.Drawing.Size(300, 28);

            this.panelDatos.Controls.Add(this.lblCodigo);
            this.panelDatos.Controls.Add(this.txtCodigo);
            this.panelDatos.Controls.Add(this.lblNombre);
            this.panelDatos.Controls.Add(this.txtNombre);
            this.panelDatos.Controls.Add(this.lblPrecioCompra);
            this.panelDatos.Controls.Add(this.txtPrecioCompra);
            this.panelDatos.Controls.Add(this.lblPrecioVenta);
            this.panelDatos.Controls.Add(this.txtPrecioVenta);
            this.panelDatos.Controls.Add(this.lblStock);
            this.panelDatos.Controls.Add(this.txtStock);
            this.panelDatos.Controls.Add(this.lblCategoria);
            this.panelDatos.Controls.Add(this.cboCategoria);

            // ==================== PANEL BOTONES ====================
            this.panelBotones.BackColor = System.Drawing.Color.White;
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBotones.Padding = new System.Windows.Forms.Padding(30, 15, 30, 15);

            // btnGuardar
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.Location = new System.Drawing.Point(30, 15);
            this.btnGuardar.Size = new System.Drawing.Size(120, 45);
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            // btnCancelar
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.Location = new System.Drawing.Point(170, 15);
            this.btnCancelar.Size = new System.Drawing.Size(120, 45);
            this.btnCancelar.Text = "❌ Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            this.panelBotones.Controls.Add(this.btnGuardar);
            this.panelBotones.Controls.Add(this.btnCancelar);

            // ==================== FORMULARIO PRINCIPAL ====================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.ClientSize = new System.Drawing.Size(600, 380);
            this.Controls.Add(this.tableLayoutPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmProductoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Producto";
            this.Load += new System.EventHandler(this.FrmProductoForm_Load);

            this.tableLayoutPanel.ResumeLayout(false);
            this.panelDatos.ResumeLayout(false);
            this.panelDatos.PerformLayout();
            this.panelBotones.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        // ==================== DECLARACIÓN DE CONTROLES ====================
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private System.Windows.Forms.Panel panelDatos;
        private System.Windows.Forms.Panel panelBotones;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblPrecioCompra;
        private System.Windows.Forms.TextBox txtPrecioCompra;
        private System.Windows.Forms.Label lblPrecioVenta;
        private System.Windows.Forms.TextBox txtPrecioVenta;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
    }
}