namespace miniPOS.Tablas
{
    public class Venta
    {
        public int VentaID { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public int ClienteID { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Impuesto { get; set; } // IVA (13%)
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }

        // Propiedad extra para guardar la lista de productos de esta venta
        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();

    }
}
