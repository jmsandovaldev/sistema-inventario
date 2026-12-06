namespace VentasSiul.Models.DTOs
{
    public class CompraDTO
    {
        public int Id { get; set; }
        public string Folio { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public int ProveedorId { get; set; }
        public string ProveedorNombre { get; set; } = string.Empty;
        public string TipoDocumento { get; set; } = "Nota";
        public string? NumeroDocumento { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = string.Empty;
        public List<DetalleCompraDTO> Detalles { get; set; } = new();
    }

    public class DetalleCompraDTO
    {
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class CompraCreateDTO
    {
        public int ProveedorId { get; set; }
        public string TipoDocumento { get; set; } = "Nota";
        public string? NumeroDocumento { get; set; }
        public List<DetalleCompraCreateDTO> Detalles { get; set; } = new();
    }

    public class DetalleCompraCreateDTO
    {
        public int ProductoId { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
 
















   }
}
