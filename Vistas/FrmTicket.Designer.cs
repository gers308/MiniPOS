namespace miniPOS.Vistas
{
    partial class FrmTicket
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
            this.panelGrid = new System.Windows.Forms.Panel();

            // ==================== CONTROLES DEL PANEL SUPERIOR ====================
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.btnConsultar = new System.Windows.Forms.Button();

            // ==================== DATAGRIDVIEW ====================
            this.dgvVentas = new System.Windows.Forms.DataGridView();

            this.tableLayoutPanel.SuspendLayout();
            this.panelSuperior.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).BeginInit();
            this.SuspendLayout();

            // ==================== TABLE LAYOUT PANEL ====================
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel.RowCount = 2;
            this.tableLayoutPanel.ColumnCount = 1;
            this.tableLayoutPanel.RowStyles.Clear();
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));   // Fila superior
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));  // Fila del grid (expansible)
            this.tableLayoutPanel.Controls.Add(this.panelSuperior, 0, 0);
            this.tableLayoutPanel.Controls.Add(this.panelGrid, 0, 1);

            // ==================== PANEL SUPERIOR ====================
            this.panelSuperior.BackColor = System.Drawing.Color.White;
            this.panelSuperior.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSuperior.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);

            // lblFecha
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFecha.Location = new System.Drawing.Point(20, 22);
            this.lblFecha.Text = "Seleccionar Fecha:";
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            // dtpFecha
            this.dtpFecha.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(180, 18);
            this.dtpFecha.Size = new System.Drawing.Size(140, 27);

            // btnConsultar
            this.btnConsultar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnConsultar.Location = new System.Drawing.Point(340, 15);
            this.btnConsultar.Size = new System.Drawing.Size(120, 35);
            this.btnConsultar.Text = "🔍 Consultar";
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);

            this.panelSuperior.Controls.Add(this.lblFecha);
            this.panelSuperior.Controls.Add(this.dtpFecha);
            this.panelSuperior.Controls.Add(this.btnConsultar);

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
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.tableLayoutPanel);
            this.Name = "FrmTicket";
            this.Text = "📅 Ventas por Día";
            this.Load += new System.EventHandler(this.FrmTicket_Load);

            this.tableLayoutPanel.ResumeLayout(false);
            this.panelSuperior.ResumeLayout(false);
            this.panelSuperior.PerformLayout();
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).EndInit();
            this.ResumeLayout(false);
        }

        // ==================== DECLARACIÓN DE CONTROLES ====================
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private System.Windows.Forms.Panel panelSuperior;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.DataGridView dgvVentas;
    }
}