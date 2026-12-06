namespace VentasSiul.Models.Entities
{
    public class ProductoComponente : EntidadBase
    {
        public int Id { get; set; }
        public int ProductoPadreId { get; set; }
        public Producto? ProductoPadre { get; set; }
        public int ComponenteId { get; set; }
        public Producto? Componente { get; set; }
        public decimal Cantidad { get; set; }
    }
}
