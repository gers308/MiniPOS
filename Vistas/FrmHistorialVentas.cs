using miniPOS.Conexion;
using miniPOS.Utilidades;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;

namespace miniPOS.Vistas
{
    public partial class FrmHistorialVentas : Form
    {
        private readonly ConexionBD conexion = new ConexionBD();
        private readonly VentaConexion _ventaConexion = new VentaConexion();

        public FrmHistorialVentas()
        {
            InitializeComponent();
        }

        private void FrmHistorialVentas_Load(object sender, EventArgs e)
        {
            // Aplicar estilo a los botones
            EstiloBotones.AplicarEstilo(btnConsultar);
            EstiloBotones.AplicarEstilo(btnVerDetalle);

            // Aplicar patrón de líneas sutiles al fondo
            Bitmap pattern = CrearPatronLineas();
            this.BackgroundImage = pattern;
            this.BackgroundImageLayout = ImageLayout.Tile;

            // Fechas por defecto: primer día del mes hasta hoy
            dtpFechaInicio.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpFechaFin.Value = DateTime.Now;

            // Cargar ventas
            CargarVentas();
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

        private void CargarVentas()
        {
            try
            {
                DataTable dt = _ventaConexion.ObtenerHistorialVentas(dtpFechaInicio.Value, dtpFechaFin.Value);
                dgvVentas.DataSource = dt;

                // Agregar columna de botón "Ver PDF" si no existe
                if (dgvVentas.Columns["VerPDF"] == null)
                {
                    DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn();
                    btnCol.Name = "VerPDF";
                    btnCol.HeaderText = "Ticket PDF";
                    btnCol.Text = "📄 Ver PDF";
                    btnCol.UseColumnTextForButtonValue = true;
                    dgvVentas.Columns.Add(btnCol);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el historial: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            CargarVentas();
        }

        private void cboFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            string seleccion = cboFiltro.SelectedItem.ToString();

            if (seleccion == "Hoy")
            {
                dtpFechaInicio.Value = DateTime.Now.Date;
                dtpFechaFin.Value = DateTime.Now.Date;
            }
            else if (seleccion == "Esta Semana")
            {
                DateTime hoy = DateTime.Now;
                int diasHastaLunes = (hoy.DayOfWeek == DayOfWeek.Sunday) ? 6 : (hoy.DayOfWeek - DayOfWeek.Monday);
                dtpFechaInicio.Value = hoy.AddDays(-diasHastaLunes).Date;
                dtpFechaFin.Value = hoy;
            }
            else if (seleccion == "Este Mes")
            {
                dtpFechaInicio.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                dtpFechaFin.Value = DateTime.Now;
            }
            CargarVentas();
        }

        private void btnVerDetalle_Click(object sender, EventArgs e)
        {
            if (dgvVentas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una venta para ver el detalle.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ventaId = Convert.ToInt32(dgvVentas.CurrentRow.Cells["VentaID"].Value);

            using (var con = conexion.ObtenerConexion())
            {
                string sql = @"SELECT p.Nombre AS Producto, dv.Cantidad, dv.PrecioUnitario, dv.SubtotalLinea
                               FROM DetalleVentas dv
                               INNER JOIN Productos p ON dv.ProductoID = p.ProductoID
                               WHERE dv.VentaID = @vid";

                var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@vid", ventaId);

                var adapter = new Microsoft.Data.SqlClient.SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                Form frmDetalle = new Form();
                frmDetalle.Text = $"Detalle de Venta #{ventaId}";
                frmDetalle.Size = new Size(500, 400);
                frmDetalle.StartPosition = FormStartPosition.CenterScreen;

                DataGridView dgvDetalle = new DataGridView();
                dgvDetalle.DataSource = dt;
                dgvDetalle.Dock = DockStyle.Fill;
                dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDetalle.ReadOnly = true;

                frmDetalle.Controls.Add(dgvDetalle);
                frmDetalle.ShowDialog();
            }
        }

        private void dgvVentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvVentas.Columns["VerPDF"].Index && e.RowIndex >= 0)
            {
                int ventaId = Convert.ToInt32(dgvVentas.Rows[e.RowIndex].Cells["VentaID"].Value);
                string cliente = dgvVentas.Rows[e.RowIndex].Cells["Cliente"].Value.ToString();
                DateTime fecha = Convert.ToDateTime(dgvVentas.Rows[e.RowIndex].Cells["Fecha"].Value);
                decimal total = Convert.ToDecimal(dgvVentas.Rows[e.RowIndex].Cells["Total"].Value);

                GenerarTicketPDF(ventaId, cliente, fecha, total);
            }
        }

        private void GenerarTicketPDF(int ventaId, string cliente, DateTime fecha, decimal total)
        {
            string ticket = ObtenerTicketTexto(ventaId, cliente, fecha, total);

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Archivos PDF (*.pdf)|*.pdf";
                saveFileDialog.FileName = $"Ticket_{ventaId}_{fecha:yyyyMMdd}.pdf";
                saveFileDialog.Title = "Guardar Ticket en PDF";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (PrintDocument printDoc = new PrintDocument())
                    {
                        printDoc.DocumentName = saveFileDialog.FileName;

                        printDoc.PrintPage += (s, ev) =>
                        {
                            ev.Graphics.DrawString(ticket, new Font("Consolas", 10), Brushes.Black, 50, 50);
                        };

                        printDoc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                        printDoc.PrinterSettings.PrintFileName = saveFileDialog.FileName;
                        printDoc.PrinterSettings.PrintToFile = true;

                        printDoc.Print();
                    }

                    DialogResult result = MessageBox.Show($"✅ Ticket guardado en PDF:\n{saveFileDialog.FileName}\n\n¿Desea abrir el archivo?",
                        "PDF Generado", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (result == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = saveFileDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                }
            }
        }

        private string ObtenerTicketTexto(int ventaId, string cliente, DateTime fecha, decimal total)
        {
            using (var con = conexion.ObtenerConexion())
            {
                string sqlVenta = "SELECT Subtotal, Impuesto, Descuento FROM Ventas WHERE VentaID = @vid";
                var cmdVenta = new Microsoft.Data.SqlClient.SqlCommand(sqlVenta, con);
                cmdVenta.Parameters.AddWithValue("@vid", ventaId);
                con.Open();

                decimal subtotal = 0;
                decimal iva = 0;
                decimal descuento = 0;

                using (var reader = cmdVenta.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        subtotal = (decimal)reader["Subtotal"];
                        iva = (decimal)reader["Impuesto"];
                        descuento = (decimal)reader["Descuento"];
                    }
                }

                string sqlDetalle = @"SELECT p.Nombre AS Producto, dv.Cantidad, dv.PrecioUnitario, dv.SubtotalLinea
                                      FROM DetalleVentas dv
                                      INNER JOIN Productos p ON dv.ProductoID = p.ProductoID
                                      WHERE dv.VentaID = @vid";

                var cmdDetalle = new Microsoft.Data.SqlClient.SqlCommand(sqlDetalle, con);
                cmdDetalle.Parameters.AddWithValue("@vid", ventaId);

                var dtDetalle = new DataTable();
                var adapter = new Microsoft.Data.SqlClient.SqlDataAdapter(cmdDetalle);
                adapter.Fill(dtDetalle);

                StringBuilder ticket = new StringBuilder();
                ticket.AppendLine("======================================================");
                ticket.AppendLine("                 MINIPOS - TICKET                     ");
                ticket.AppendLine($"                     N° {ventaId}                      ");
                ticket.AppendLine("======================================================");
                ticket.AppendLine($"Fecha: {fecha:dd/MM/yyyy HH:mm:ss}");
                ticket.AppendLine($"Cliente: {cliente}");
                ticket.AppendLine("======================================================");
                ticket.AppendLine($"{"Cant",-5} {"Producto",-30} {"Precio",8} {"Total",8}");
                ticket.AppendLine("------------------------------------------------------");

                foreach (DataRow row in dtDetalle.Rows)
                {
                    string producto = row["Producto"].ToString();
                    int cantidad = (int)row["Cantidad"];
                    decimal precio = (decimal)row["PrecioUnitario"];
                    decimal subtotalLinea = (decimal)row["SubtotalLinea"];

                    ticket.AppendLine($"{cantidad,-5} {producto,-30} ${precio,7:F2} ${subtotalLinea,7:F2}");
                }

                ticket.AppendLine("------------------------------------------------------");
                ticket.AppendLine($"{"Subtotal:",-43} ${subtotal,7:F2}");
                ticket.AppendLine($"{"IVA (13%):",-43} ${iva,7:F2}");
                ticket.AppendLine($"{"Descuento:",-43} ${descuento,7:F2}");
                ticket.AppendLine("======================================================");
                ticket.AppendLine($"{"TOTAL:",-43} ${total,7:F2}");
                ticket.AppendLine("======================================================");
                ticket.AppendLine("               ¡Gracias por su compra!");
                ticket.AppendLine("======================================================");

                return ticket.ToString();
            }
        }
    }
}