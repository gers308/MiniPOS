namespace miniPOS.Vistas
{
    partial class FrmNuevaVenta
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
            this.panelSuperior = new System.Windows.Forms.Panel();
            this.panelCarrito = new System.Windows.Forms.Panel();
            this.panelTotales = new System.Windows.Forms.Panel();
            this.panelBotones = new System.Windows.Forms.Panel();

            // ==================== CONTROLES DEL PANEL SUPERIOR ====================
            this.lblCliente = new System.Windows.Forms.Label();
            this.cboCliente = new System.Windows.Forms.ComboBox();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblProducto = new System.Windows.Forms.Label();
            this.cboProducto = new System.Windows.Forms.ComboBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();

            // ==================== CONTROLES DEL PANEL CARRITO ====================
            this.dgvDetalle = new System.Windows.Forms.DataGridView();

            // ==================== CONTROLES DEL PANEL TOTALES ====================
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.txtSubtotal = new System.Windows.Forms.TextBox();
            this.lblIVA = new System.Windows.Forms.Label();
            this.txtIVA = new System.Windows.Forms.TextBox();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.txtDescuento = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();

            // ==================== CONTROLES DEL PANEL BOTONES ====================
            this.btnFinalizar = new System.Windows.Forms.Button();

            this.tableLayoutPanel.SuspendLayout();
            this.panelSuperior.SuspendLayout();
            this.panelCarrito.SuspendLayout();
            this.panelTotales.SuspendLayout();
            this.panelBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).BeginInit();
            this.SuspendLayout();

            // ==================== TABLE LAYOUT PANEL ====================
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel.RowCount = 4;
            this.tableLayoutPanel.ColumnCount = 2;
            this.tableLayoutPanel.RowStyles.Clear();
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));  // Fila superior
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));   // Fila del carrito (expansible)
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));  // Fila de totales
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));   // Fila de botones

            this.tableLayoutPanel.ColumnStyles.Clear();
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.tableLayoutPanel.Controls.Add(this.panelSuperior, 0, 0);
            this.tableLayoutPanel.Controls.Add(this.panelCarrito, 0, 1);
            this.tableLayoutPanel.Controls.Add(this.panelTotales, 0, 2);
            this.tableLayoutPanel.Controls.Add(this.panelBotones, 0, 3);

            // ==================== PANEL SUPERIOR ====================
            this.panelSuperior.BackColor = System.Drawing.Color.White;
            this.panelSuperior.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSuperior.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);

            // lblCliente
            this.lblCliente.AutoSize = true;
            this.lblCliente.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCliente.Location = new System.Drawing.Point(20, 25);
            this.lblCliente.Text = "Cliente:";
            this.lblCliente.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // cboCliente
            this.cboCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCliente.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCliente.Location = new System.Drawing.Point(100, 20);
            this.cboCliente.Size = new System.Drawing.Size(250, 25);

            // lblFecha
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFecha.Location = new System.Drawing.Point(400, 25);
            this.lblFecha.Text = "Fecha:";
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // dtpFecha
            this.dtpFecha.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(470, 20);
            this.dtpFecha.Size = new System.Drawing.Size(120, 25);

            // lblProducto
            this.lblProducto.AutoSize = true;
            this.lblProducto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProducto.Location = new System.Drawing.Point(20, 65);
            this.lblProducto.Text = "Producto:";
            this.lblProducto.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // cboProducto
            this.cboProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProducto.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboProducto.Location = new System.Drawing.Point(100, 60);
            this.cboProducto.Size = new System.Drawing.Size(300, 25);

            // lblCantidad
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCantidad.Location = new System.Drawing.Point(430, 65);
            this.lblCantidad.Text = "Cantidad:";
            this.lblCantidad.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // txtCantidad
            this.txtCantidad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCantidad.Location = new System.Drawing.Point(520, 60);
            this.txtCantidad.Size = new System.Drawing.Size(80, 25);
            this.txtCantidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // btnAgregar
            this.btnAgregar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAgregar.Location = new System.Drawing.Point(620, 55);
            this.btnAgregar.Size = new System.Drawing.Size(100, 35);
            this.btnAgregar.Text = "➕ Agregar";
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);

            this.panelSuperior.Controls.Add(this.lblCliente);
            this.panelSuperior.Controls.Add(this.cboCliente);
            this.panelSuperior.Controls.Add(this.lblFecha);
            this.panelSuperior.Controls.Add(this.dtpFecha);
            this.panelSuperior.Controls.Add(this.lblProducto);
            this.panelSuperior.Controls.Add(this.cboProducto);
            this.panelSuperior.Controls.Add(this.lblCantidad);
            this.panelSuperior.Controls.Add(this.txtCantidad);
            this.panelSuperior.Controls.Add(this.btnAgregar);

            // ==================== PANEL CARRITO ====================
            this.panelCarrito.BackColor = System.Drawing.Color.White;
            this.panelCarrito.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCarrito.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);

            // dgvDetalle
            this.dgvDetalle.AllowUserToAddRows = false;
            this.dgvDetalle.AllowUserToDeleteRows = false;
            this.dgvDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalle.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetalle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDetalle.ReadOnly = true;
            this.dgvDetalle.RowHeadersVisible = false;
            this.dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // Estilo de las cabeceras del grid
            this.dgvDetalle.EnableHeadersVisualStyles = false;
            this.dgvDetalle.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.dgvDetalle.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvDetalle.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvDetalle.ColumnHeadersHeight = 35;

            // Estilo de las filas del grid
            this.dgvDetalle.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvDetalle.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.dgvDetalle.RowTemplate.Height = 30;
            this.dgvDetalle.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 248, 248);

            this.panelCarrito.Controls.Add(this.dgvDetalle);

            // ==================== PANEL TOTALES ====================
            this.panelTotales.BackColor = System.Drawing.Color.White;
            this.panelTotales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTotales.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);

            // lblSubtotal
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSubtotal.Location = new System.Drawing.Point(450, 20);
            this.lblSubtotal.Text = "Subtotal:";
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // txtSubtotal
            this.txtSubtotal.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSubtotal.Location = new System.Drawing.Point(550, 15);
            this.txtSubtotal.Size = new System.Drawing.Size(150, 27);
            this.txtSubtotal.ReadOnly = true;
            this.txtSubtotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSubtotal.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            // lblIVA
            this.lblIVA.AutoSize = true;
            this.lblIVA.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblIVA.Location = new System.Drawing.Point(450, 55);
            this.lblIVA.Text = "IVA (13%):";
            this.lblIVA.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // txtIVA
            this.txtIVA.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtIVA.Location = new System.Drawing.Point(550, 50);
            this.txtIVA.Size = new System.Drawing.Size(150, 27);
            this.txtIVA.ReadOnly = true;
            this.txtIVA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtIVA.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            // lblDescuento
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDescuento.Location = new System.Drawing.Point(450, 90);
            this.lblDescuento.Text = "Descuento:";
            this.lblDescuento.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // txtDescuento
            this.txtDescuento.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDescuento.Location = new System.Drawing.Point(550, 85);
            this.txtDescuento.Size = new System.Drawing.Size(150, 27);
            this.txtDescuento.Text = "0";
            this.txtDescuento.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDescuento.TextChanged += new System.EventHandler(this.txtDescuento_TextChanged);

            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(450, 125);
            this.lblTotal.Text = "TOTAL:";
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60);

            // txtTotal
            this.txtTotal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.txtTotal.Location = new System.Drawing.Point(550, 120);
            this.txtTotal.Size = new System.Drawing.Size(150, 32);
            this.txtTotal.ReadOnly = true;
            this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTotal.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.txtTotal.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60);

            this.panelTotales.Controls.Add(this.lblSubtotal);
            this.panelTotales.Controls.Add(this.txtSubtotal);
            this.panelTotales.Controls.Add(this.lblIVA);
            this.panelTotales.Controls.Add(this.txtIVA);
            this.panelTotales.Controls.Add(this.lblDescuento);
            this.panelTotales.Controls.Add(this.txtDescuento);
            this.panelTotales.Controls.Add(this.lblTotal);
            this.panelTotales.Controls.Add(this.txtTotal);

            // ==================== PANEL BOTONES ====================
            this.panelBotones.BackColor = System.Drawing.Color.White;
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBotones.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);

            // btnFinalizar
            this.btnFinalizar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnFinalizar.Location = new System.Drawing.Point(550, 10);
            this.btnFinalizar.Size = new System.Drawing.Size(150, 45);
            this.btnFinalizar.Text = "✅ Finalizar Venta";
            this.btnFinalizar.Click += new System.EventHandler(this.btnFinalizar_Click);

            this.panelBotones.Controls.Add(this.btnFinalizar);

            // ==================== FORMULARIO PRINCIPAL ====================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.tableLayoutPanel);
            this.Name = "FrmNuevaVenta";
            this.Text = "🛒 Nueva Venta";
            this.Load += new System.EventHandler(this.FrmNuevaVenta_Load);

            this.tableLayoutPanel.ResumeLayout(false);
            this.panelSuperior.ResumeLayout(false);
            this.panelSuperior.PerformLayout();
            this.panelCarrito.ResumeLayout(false);
            this.panelTotales.ResumeLayout(false);
            this.panelTotales.PerformLayout();
            this.panelBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).EndInit();
            this.ResumeLayout(false);
        }

        // ==================== DECLARACIÓN DE CONTROLES ====================
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private System.Windows.Forms.Panel panelSuperior;
        private System.Windows.Forms.Panel panelCarrito;
        private System.Windows.Forms.Panel panelTotales;
        private System.Windows.Forms.Panel panelBotones;

        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.ComboBox cboCliente;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.ComboBox cboProducto;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.Button btnAgregar;

        private System.Windows.Forms.DataGridView dgvDetalle;

        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.Label lblIVA;
        private System.Windows.Forms.TextBox txtIVA;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.TextBox txtDescuento;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtTotal;

        private System.Windows.Forms.Button btnFinalizar;
    }
}