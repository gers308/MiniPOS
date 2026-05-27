using miniPOS.Tablas;

namespace miniPOS.Logica
{
    public class CalculosVenta
    {
        // Se define IVA como una constante (13%)
        private const decimal PORCENTAJE_IVA = 0.13m;

        public Venta CalcularTotales(List<DetalleVenta> listaDetalles, decimal descuentoManual = 0)
        {
            // 1. El subtotal de todas las líneas (Cantidad * Precio)
            decimal subtotal = 0;
            foreach (var item in listaDetalles)
            {
                subtotal += item.SubtotalLinea;
            }

            // 2. El IVA sobre ese subtotal
            decimal impuesto = subtotal * PORCENTAJE_IVA;

            // 3. Se calcula el Total Final
            decimal total = (subtotal + impuesto) - descuentoManual;

            // 4. Retornamos un objeto Venta con los cálculos listos
            return new Venta
            {
                Subtotal = subtotal,
                Impuesto = impuesto,
                Descuento = descuentoManual,
                Total = total,
                Detalles = listaDetalles // Se adjuntan los productos a la venta
            };
        }
    }
}