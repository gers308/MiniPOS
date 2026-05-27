using miniPOS.Conexion;
using miniPOS.Logica;
using miniPOS.Tablas;
using miniPOS.Utilidades;
using System.Data;
using System.Drawing.Printing;
using System.Text;

namespace miniPOS.Vistas
{
    public partial class FrmNuevaVenta : Form
    {
        //Conexión a la base de datos (provee el método ObtenerConexion)
        private readonly ConexionBD conexion = new ConexionBD();

        //Clase que guarda la venta en la BD (usa transacciones para asegurar la integridad)
        private readonly VentaConexion ventaConexion = new VentaConexion();

        //Clase que calcula subtotal, IVA (13%) y total
        private readonly CalculosVenta calculos = new CalculosVenta();

        //Tabla en memoria para el carrito de compras (DataTable temporal)
        private DataTable dtDetalle = new DataTable();

        //Constructor - se ejecuta automáticamente al crear el formulario
        public FrmNuevaVenta()
        {
            InitializeComponent(); //Crea los botones, ComboBox, DateTimePicker y demás controles
            ConfigurarTablaDetalle(); //Crea la estructura del carrito (5 columnas)
        }

        //Configurar la estructura del carrito de compras (5 columnas)
        private void ConfigurarTablaDetalle()
        {
            //Agregar columna ProductoID (entero) - se guarda para la BD
            dtDetalle.Columns.Add("ProductoID", typeof(int));

            //Agregar columna Producto (texto) - nombre del producto para mostrar
            dtDetalle.Columns.Add("Producto", typeof(string));

            //Agregar columna Precio (decimal) - precio unitario del producto
            dtDetalle.Columns.Add("Precio", typeof(decimal));

            //Agregar columna Cantidad (entero) - cuántas unidades lleva el cliente
            dtDetalle.Columns.Add("Cantidad", typeof(int));

            //Agregar columna Subtotal (decimal) - resultado de Precio × Cantidad
            dtDetalle.Columns.Add("Subtotal", typeof(decimal));

            //Mostrar la tabla en el DataGridView que ve el usuario
            dgvDetalle.DataSource = dtDetalle;
        }

        //Evento Load - se ejecuta cuando el formulario se abre por primera vez
        private void FrmNuevaVenta_Load(object sender, EventArgs e)
        {
            //Color de fondo del formulario (azul clarito)
            this.BackColor = Color.FromArgb(230, 240, 255);

            //Botón Agregar: color verde y texto blanco
            btnAgregar.BackColor = Color.FromArgb(0, 150, 50);
            btnAgregar.ForeColor = Color.White;

            //Botón Finalizar: color azul y texto blanco
            btnFinalizar.BackColor = Color.FromArgb(0, 100, 200);
            btnFinalizar.ForeColor = Color.White;
            EstiloBotones.AplicarEstilo(btnAgregar);
            EstiloBotones.AplicarEstilo(btnFinalizar);

            //Cargar la lista de clientes en el ComboBox cboCliente
            CargarClientes();

            //Cargar la lista de productos en el ComboBox cboProducto (solo con stock)
            CargarProductos();

            //Poner la fecha actual en el DateTimePicker
            dtpFecha.Value = DateTime.Now;
        }

        //Cargar todos los clientes en el ComboBox cboCliente
        private void CargarClientes()
        {
            using (var con = conexion.ObtenerConexion())
            {
                //Consulta SQL: obtener ID y nombre de todos los clientes
                string sql = "SELECT ClienteID, NombreCompleto FROM Clientes";
                var adapter = new Microsoft.Data.SqlClient.SqlDataAdapter(sql, con);
                var dt = new DataTable();
                adapter.Fill(dt); //Llenar DataTable con los resultados

                //Asignar los datos al ComboBox
                cboCliente.DataSource = dt;
                cboCliente.DisplayMember = "NombreCompleto"; //Lo que ve el usuario
                cboCliente.ValueMember = "ClienteID";        //Lo que se guarda (ID numérico)
            }
        }

        //Cargar productos en el ComboBox cboProducto (solo los que tienen stock disponible)
        private void CargarProductos()
        {
            using (var con = conexion.ObtenerConexion())
            {
                //WHERE Stock > 0 → solo productos que se pueden vender
                string sql = "SELECT ProductoID, Nombre, PrecioVenta FROM Productos WHERE Stock > 0";
                var adapter = new Microsoft.Data.SqlClient.SqlDataAdapter(sql, con);
                var dt = new DataTable();
                adapter.Fill(dt);

                //Asignar los datos al ComboBox
                cboProducto.DataSource = dt;
                cboProducto.DisplayMember = "Nombre";      //Lo que ve el usuario
                cboProducto.ValueMember = "ProductoID";    //Lo que se guarda (ID numérico)
            }
        }

        //Botón Agregar - añade un producto al carrito de compras
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                //Validar que haya un producto seleccionado en el ComboBox
                if (cboProducto.SelectedValue == null) return;

                //Obtener el ID del producto seleccionado
                int productoId = Convert.ToInt32(cboProducto.SelectedValue);

                //Obtener el nombre del producto (texto que se ve en el ComboBox)
                string nombre = cboProducto.Text;

                //Obtener el precio de venta (desde la fila seleccionada del ComboBox)
                DataRowView drv = (DataRowView)cboProducto.SelectedItem;
                decimal precio = Convert.ToDecimal(drv["PrecioVenta"]);

                //Obtener la cantidad que escribió el usuario
                int cantidad = int.Parse(txtCantidad.Text);

                //Calcular el subtotal de esta línea (precio × cantidad)
                decimal subtotal = precio * cantidad;

                //Agregar una nueva fila al DataTable del carrito
                dtDetalle.Rows.Add(productoId, nombre, precio, cantidad, subtotal);

                //Recalcular los totales (subtotal general, IVA, total final)
                CalcularTotales();

                //Limpiar el campo de cantidad y poner el cursor ahí para la siguiente venta
                txtCantidad.Clear();
                txtCantidad.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        //Calcular los totales: subtotal general, IVA (13%) y total final
        private void CalcularTotales()
        {
            //Sumar todos los subtotales de cada línea del carrito
            decimal subtotal = 0;
            foreach (DataRow row in dtDetalle.Rows)
            {
                subtotal += Convert.ToDecimal(row["Subtotal"]);
            }

            //Obtener el descuento ingresado por el usuario (si está vacío, es 0)
            decimal descuento = string.IsNullOrEmpty(txtDescuento.Text) ? 0 : decimal.Parse(txtDescuento.Text);

            //Calcular el IVA (13% sobre el subtotal)
            decimal iva = subtotal * 0.13m;

            //Calcular el total final (subtotal + IVA - descuento)
            decimal total = subtotal + iva - descuento;

            //Mostrar los resultados en los TextBox con formato de 2 decimales
            txtSubtotal.Text = subtotal.ToString("F2");
            txtIVA.Text = iva.ToString("F2");
            txtTotal.Text = total.ToString("F2");
        }

        //Evento TextChanged - se ejecuta cada vez que el usuario escribe en el campo descuento
        //Esto permite que el total se actualice en tiempo real
        private void txtDescuento_TextChanged(object sender, EventArgs e)
        {
            CalcularTotales();
        }

        //Generar el texto del ticket (formato bonito para mostrar o imprimir)
        private string GenerarTicket(Venta venta)
        {
            //Obtener el nombre del cliente desde el ComboBox
            string nombreCliente = cboCliente.Text;

            //StringBuilder es más eficiente que concatenar strings
            StringBuilder ticket = new StringBuilder();
            ticket.AppendLine("======================================================");
            ticket.AppendLine("                 MINIPOS - TICKET                     ");
            ticket.AppendLine("======================================================");
            ticket.AppendLine($"Fecha: {venta.Fecha:dd/MM/yyyy HH:mm:ss}             ");
            ticket.AppendLine($"Cliente: {nombreCliente}                             ");
            ticket.AppendLine("======================================================");
            ticket.AppendLine($"{"Cant",-5} {"Producto",-25} {"Precio",8} {"Total",8}");
            ticket.AppendLine("------------------------------------------------------");

            //Recorrer cada producto vendido y agregar una línea al ticket
            foreach (var detalle in venta.Detalles)
            {
                string producto = detalle.NombreProducto ?? "Producto"; //Si es null, poner "Producto"
                ticket.AppendLine($"{detalle.Cantidad,-5} {producto,-25} ${detalle.PrecioUnitario,7:F2} ${detalle.SubtotalLinea,7:F2}");
            }

            //Agregar la sección de totales
            ticket.AppendLine("-------------------------------------------------------");
            ticket.AppendLine($"{"Subtotal:",-38} ${venta.Subtotal,7:F2}              ");
            ticket.AppendLine($"{"IVA (13%):",-38} ${venta.Impuesto,7:F2}             ");
            ticket.AppendLine($"{"Descuento:",-38} ${venta.Descuento,7:F2}            ");
            ticket.AppendLine("=======================================================");
            ticket.AppendLine($"{"TOTAL:",-38} ${venta.Total,7:F2}");
            ticket.AppendLine("=======================================================");
            ticket.AppendLine("               ¡Gracias por su compra!");
            ticket.AppendLine("=======================================================");

            return ticket.ToString();
        }

        //Guardar el ticket como archivo PDF usando la impresora virtual "Microsoft Print to PDF"
        private void GuardarPDFDirectamente(string ticket, Venta venta)
        {
            //Ventana "Guardar como" para que el usuario elija dónde guardar el PDF
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                //Filtro: solo mostrar archivos PDF
                saveFileDialog.Filter = "Archivos PDF (*.pdf)|*.pdf";

                //Nombre sugerido: Ticket_ID_FechaHora.pdf
                saveFileDialog.FileName = $"Ticket_{venta.VentaID}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                //Título de la ventana
                saveFileDialog.Title = "Guardar Ticket en PDF";

                //Si el usuario hace clic en "Guardar" (no en "Cancelar")
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    //Crear un documento para imprimir
                    using (PrintDocument printDoc = new PrintDocument())
                    {
                        printDoc.DocumentName = saveFileDialog.FileName;

                        //Evento que se ejecuta al imprimir: dibuja el ticket en la página
                        printDoc.PrintPage += (s, ev) =>
                        {
                            //Dibujar el ticket en la posición (x=50, y=50) con fuente Consolas tamaño 10
                            ev.Graphics.DrawString(ticket, new Font("Consolas", 10), Brushes.Black, 50, 50);
                        };

                        //Configurar la impresora virtual "Microsoft Print to PDF"
                        printDoc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                        printDoc.PrinterSettings.PrintFileName = saveFileDialog.FileName;
                        printDoc.PrinterSettings.PrintToFile = true; //Guardar en archivo, no en papel

                        printDoc.Print(); //Generar el PDF
                    }

                    //Preguntar al usuario si quiere abrir el PDF recién generado
                    DialogResult result = MessageBox.Show($"Ticket guardado en PDF:\n{saveFileDialog.FileName}\n\n¿Desea abrir el archivo?",
                        "PDF Generado", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (result == DialogResult.Yes)
                    {
                        //Abrir el PDF con el programa predeterminado (Adobe Reader, Edge, etc.)
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = saveFileDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                }
            }
        }

        //Botón Finalizar Venta - guarda la venta en la BD y genera el ticket PDF
        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            //Validación: el carrito no puede estar vacío
            if (dtDetalle.Rows.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto.");
                return;
            }

            try
            {
                //Crear el objeto Venta con los datos de la cabecera
                var venta = new Venta
                {
                    ClienteID = Convert.ToInt32(cboCliente.SelectedValue), //ID del cliente seleccionado
                    Subtotal = decimal.Parse(txtSubtotal.Text),            //Subtotal calculado
                    Impuesto = decimal.Parse(txtIVA.Text),                 //IVA calculado
                    Descuento = decimal.Parse(txtDescuento.Text),          //Descuento ingresado
                    Total = decimal.Parse(txtTotal.Text),                  //Total final
                    Fecha = dtpFecha.Value                                 //Fecha de la venta
                };

                //Recorrer cada fila del carrito y agregar los detalles a la venta
                foreach (DataRow row in dtDetalle.Rows)
                {
                    venta.Detalles.Add(new DetalleVenta
                    {
                        ProductoID = Convert.ToInt32(row["ProductoID"]),
                        NombreProducto = row["Producto"].ToString(),        //Nombre para el ticket
                        Cantidad = Convert.ToInt32(row["Cantidad"]),
                        PrecioUnitario = Convert.ToDecimal(row["Precio"]),
                        SubtotalLinea = Convert.ToDecimal(row["Subtotal"])
                    });
                }

                //Guardar la venta en la base de datos (usa transacción: todo o nada)
                if (ventaConexion.GuardarVenta(venta))
                {
                    //Generar el texto del ticket
                    string ticket = GenerarTicket(venta);

                    //Guardar el ticket como archivo PDF
                    GuardarPDFDirectamente(ticket, venta);

                    //Limpiar el carrito para la siguiente venta
                    dtDetalle.Clear();
                    CalcularTotales();      //Poner todos los totales en 0
                    txtDescuento.Text = "0"; //Resetear el descuento
                }
                else
                {
                    MessageBox.Show("Error al guardar la venta.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvDetalle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}