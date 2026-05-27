using Microsoft.Data.SqlClient;
using miniPOS.Tablas;
using System.Data;

namespace miniPOS.Conexion
{
    public class VentaConexion
    {
        private readonly ConexionBD conexion = new ConexionBD();

        public bool GuardarVenta(Venta venta)
        {
            using (var con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    // 1. Insertar Cabecera de Venta y capturar ID y fecha generada por la BD
                    // Usamos OUTPUT para traer la Fecha calculada por SYSDATETIME() en el servidor
                    string sqlVenta = @"INSERT INTO Ventas (ClienteID, Subtotal, Impuesto, Descuento, Total) 
                                        OUTPUT INSERTED.VentaID, INSERTED.Fecha
                                        VALUES (@cli, @sub, @imp, @des, @tot);";

                    SqlCommand cmdVenta = new SqlCommand(sqlVenta, con, transaccion);
                    cmdVenta.Parameters.AddWithValue("@cli", venta.ClienteID);
                    cmdVenta.Parameters.AddWithValue("@sub", venta.Subtotal);
                    cmdVenta.Parameters.AddWithValue("@imp", venta.Impuesto);
                    cmdVenta.Parameters.AddWithValue("@des", venta.Descuento);
                    cmdVenta.Parameters.AddWithValue("@tot", venta.Total);

                    using (var reader = cmdVenta.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            venta.VentaID = Convert.ToInt32(reader["VentaID"]);
                            venta.Fecha = Convert.ToDateTime(reader["Fecha"]);
                        }
                    }

                    // 2. Insertar Detalles y Actualizar Stock
                    foreach (var det in venta.Detalles)
                    {
                        string sqlDetalle = @"INSERT INTO DetalleVentas (VentaID, ProductoID, Cantidad, PrecioUnitario, SubtotalLinea) 
                                              VALUES (@vid, @pid, @cant, @pre, @subl)";
                        SqlCommand cmdDet = new SqlCommand(sqlDetalle, con, transaccion);
                        cmdDet.Parameters.AddWithValue("@vid", venta.VentaID);
                        cmdDet.Parameters.AddWithValue("@pid", det.ProductoID);
                        cmdDet.Parameters.AddWithValue("@cant", det.Cantidad);
                        cmdDet.Parameters.AddWithValue("@pre", det.PrecioUnitario);
                        cmdDet.Parameters.AddWithValue("@subl", det.SubtotalLinea);
                        cmdDet.ExecuteNonQuery();

                        // Actualizar Stock en tabla Productos
                        string sqlStock = "UPDATE Productos SET Stock = Stock - @cant WHERE ProductoID = @pid";
                        SqlCommand cmdStock = new SqlCommand(sqlStock, con, transaccion);
                        cmdStock.Parameters.AddWithValue("@cant", det.Cantidad);
                        cmdStock.Parameters.AddWithValue("@pid", det.ProductoID);
                        cmdStock.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    return true;
                }
                catch
                {
                    transaccion.Rollback();
                    return false;
                }
            }
        }

        // Coonsulta de historial
        public DataTable ObtenerHistorialVentas(DateTime inicio, DateTime fin)
        {
            using (var con = conexion.ObtenerConexion())
            {
                string sql = @"SELECT v.VentaID, v.Fecha, c.NombreCompleto AS Cliente, 
                                      v.Subtotal, v.Impuesto, v.Descuento, v.Total
                               FROM Ventas v
                               INNER JOIN Clientes c ON v.ClienteID = c.ClienteID
                               WHERE v.Fecha >= @fechaInicio AND v.Fecha <= @fechaFin
                               ORDER BY v.Fecha DESC";

                var cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@fechaInicio", inicio.Date);
                cmd.Parameters.AddWithValue("@fechaFin", fin.Date.AddDays(1).AddSeconds(-1));

                var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}