namespace miniPOS.Vistas
{
    partial class FrmHistorialVentas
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
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.panelGrid = new System.Windows.Forms.Panel();

            // ==================== CONTROLES DEL PANEL FILTROS ====================
            this.lblFechaInicio = new System.Windows.Forms.Label();
            this.dtpFechaInicio = new System.Windows.Forms.DateTimePicker();
            this.lblFechaFin = new System.Windows.Forms.Label();
            this.dtpFechaFin = new System.Windows.Forms.DateTimePicker();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.lblFiltro = new System.Windows.Forms.Label();
            this.cboFiltro = new System.Windows.Forms.ComboBox();

            // ==================== CONTROLES DEL PANEL BOTONES ====================
            this.btnVerDetalle = new System.Windows.Forms.Button();

            // ==================== DATAGRIDVIEW ====================
            this.dgvVentas = new System.Windows.Forms.DataGridView();

            this.tableLayoutPanel.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            this.panelBotones.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).BeginInit();
            this.SuspendLayout();

            // ==================== TABLE LAYOUT PANEL ====================
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel.RowCount = 3;
            this.tableLayoutPanel.ColumnCount = 1;
            this.tableLayoutPanel.RowStyles.Clear();
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));  // Fila de filtros
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));   // Fila de botones
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));  // Fila del grid (expansible)
            this.tableLayoutPanel.Controls.Add(this.panelFiltros, 0, 0);
            this.tableLayoutPanel.Controls.Add(this.panelBotones, 0, 1);
            this.tableLayoutPanel.Controls.Add(this.panelGrid, 0, 2);

            // ==================== PANEL FILTROS ====================
            this.panelFiltros.BackColor = System.Drawing.Color.White;
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFiltros.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);

            // lblFechaInicio
            this.lblFechaInicio.AutoSize = true;
            this.lblFechaInicio.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFechaInicio.Location = new System.Drawing.Point(20, 22);
            this.lblFechaInicio.Text = "Desde:";
            this.lblFechaInicio.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // dtpFechaInicio
            this.dtpFechaInicio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFechaInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaInicio.Location = new System.Drawing.Point(90, 18);
            this.dtpFechaInicio.Size = new System.Drawing.Size(120, 25);

            // lblFechaFin
            this.lblFechaFin.AutoSize = true;
            this.lblFechaFin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFechaFin.Location = new System.Drawing.Point(240, 22);
            this.lblFechaFin.Text = "Hasta:";
            this.lblFechaFin.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // dtpFechaFin
            this.dtpFechaFin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaFin.Location = new System.Drawing.Point(300, 18);
            this.dtpFechaFin.Size = new System.Drawing.Size(120, 25);

            // btnConsultar
            this.btnConsultar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConsultar.Location = new System.Drawing.Point(440, 15);
            this.btnConsultar.Size = new System.Drawing.Size(100, 30);
            this.btnConsultar.Text = "🔍 Consultar";
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);

            // lblFiltro
            this.lblFiltro.AutoSize = true;
            this.lblFiltro.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFiltro.Location = new System.Drawing.Point(20, 65);
            this.lblFiltro.Text = "Filtro rápido:";
            this.lblFiltro.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // cboFiltro
            this.cboFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFiltro.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboFiltro.Items.AddRange(new object[] { "Todas", "Hoy", "Esta Semana", "Este Mes" });
            this.cboFiltro.Location = new System.Drawing.Point(130, 60);
            this.cboFiltro.Size = new System.Drawing.Size(150, 25);
            this.cboFiltro.SelectedIndex = 0;
            this.cboFiltro.SelectedIndexChanged += new System.EventHandler(this.cboFiltro_SelectedIndexChanged);

            this.panelFiltros.Controls.Add(this.lblFechaInicio);
            this.panelFiltros.Controls.Add(this.dtpFechaInicio);
            this.panelFiltros.Controls.Add(this.lblFechaFin);
            this.panelFiltros.Controls.Add(this.dtpFechaFin);
            this.panelFiltros.Controls.Add(this.btnConsultar);
            this.panelFiltros.Controls.Add(this.lblFiltro);
            this.panelFiltros.Controls.Add(this.cboFiltro);

            // ==================== PANEL BOTONES ====================
            this.panelBotones.BackColor = System.Drawing.Color.White;
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBotones.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);

            // btnVerDetalle
            this.btnVerDetalle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnVerDetalle.Location = new System.Drawing.Point(20, 10);
            this.btnVerDetalle.Size = new System.Drawing.Size(130, 35);
            this.btnVerDetalle.Text = "📋 Ver Detalle";
            this.btnVerDetalle.Click += new System.EventHandler(this.btnVerDetalle_Click);

            this.panelBotones.Controls.Add(this.btnVerDetalle);

            // ==================== PANEL GRID ====================
            this.panelGrid.BackColor = System.Drawing.Color.White;
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Padding = new System.Windows.Forms.Padding(20, 0, 20, 20);

            // dgvVentas
            this.dgvVentas.AllowUserToAddRows = false;
            this.dgvVentas.AllowUserToDeleteRows = false;
            this.dgvVentas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVentas.BackgroundColor = System.Drawing.Color.White;
            this.dgvVentas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvVentas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVentas.ReadOnly = true;
            this.dgvVentas.RowHeadersVisible = false;
            this.dgvVentas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVentas.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVentas_CellContentClick);

            // Estilo de las cabeceras del grid
            this.dgvVentas.EnableHeadersVisualStyles = false;
            this.dgvVentas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.dgvVentas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvVentas.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvVentas.ColumnHeadersHeight = 35;

            // Estilo de las filas del grid
            this.dgvVentas.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvVentas.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.dgvVentas.RowTemplate.Height = 30;
            this.dgvVentas.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 248, 248);

            this.panelGrid.Controls.Add(this.dgvVentas);

            // ==================== FORMULARIO PRINCIPAL ====================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.tableLayoutPanel);
            this.Name = "FrmHistorialVentas";
            this.Text = "📊 Historial de Ventas";
            this.Load += new System.EventHandler(this.FrmHistorialVentas_Load);

            this.tableLayoutPanel.ResumeLayout(false);
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            this.panelBotones.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).EndInit();
            this.ResumeLayout(false);
        }

        // ==================== DECLARACIÓN DE CONTROLES ====================
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.Panel panelBotones;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Label lblFechaInicio;
        private System.Windows.Forms.DateTimePicker dtpFechaInicio;
        private System.Windows.Forms.Label lblFechaFin;
        private System.Windows.Forms.DateTimePicker dtpFechaFin;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.ComboBox cboFiltro;
        private System.Windows.Forms.Button btnVerDetalle;
        private System.Windows.Forms.DataGridView dgvVentas;
    }
}