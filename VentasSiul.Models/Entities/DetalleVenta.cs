using VentasSiul.Models.Enums;

namespace VentasSiul.Models.Entities
{
    public class DetalleVenta : EntidadBase
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public Venta? Venta { get; set; }
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }
        
        public decimal Cantidad { get; set; }
        public decimal PrecioOriginal { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Descuento { get; set; }
        public TipoDescuento? TipoDescuento { get; set; }
        public bool AplicoMayoreo { get; set; }
        public decimal Subtotal { get; set; }
    }
}
