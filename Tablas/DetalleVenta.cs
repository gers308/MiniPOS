namespace miniPOS.Tablas
{
    public class DetalleVenta
    {
        public int DetalleID { get; set; }
        public int VentaID { get; set; }
        public int ProductoID { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal SubtotalLinea { get; set; } // Cantidad * PrecioUnitario

        // Propiedad que ayuda a mostrar el nombre en el ticket
        public string? NombreProducto { get; set; }
    }
}
