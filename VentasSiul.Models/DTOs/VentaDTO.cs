namespace VentasSiul.Models.DTOs
{
    public class VentaDTO
    {
        public int Id { get; set; }
        public string Folio { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public int? ClienteId { get; set; }
        public string ClienteNombre { get; set; } = "General";
        public decimal Subtotal { get; set; }
        public decimal DescuentoTotal { get; set; }
        public decimal Total { get; set; }
        public decimal MontoPagado { get; set; }
        public decimal SaldoPendiente { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string FormaPago { get; set; } = string.Empty;
        public DateTime? FechaPagoCompleto { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public DateTime? FechaEntrega { get; set; }
        public bool EstaFacturada { get; set; }
        public string? Notas { get; set; }
        public string? MotivoCancelacion { get; set; }
        public List<DetalleVentaDTO> Detalles { get; set; } = new();
        public List<PagoVentaDTO> Pagos { get; set; } = new();
    }

    public class DetalleVentaDTO
    {
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
        public string ProductoCodigo { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
        public decimal PrecioOriginal { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Descuento { get; set; }
        public string? TipoDescuento { get; set; }
 













       public bool AplicoMayoreo { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class PagoVentaDTO
    {
        public int Id { get; set; }
        public decimal Monto { get; set; }
        public string FormaPago { get; set; } = string.Empty;
        public string? Referencia { get; set; }
        public string? Notas { get; set; }
        public DateTime Fecha { get; set; }
    }

 













   public class VentaCreateDTO
    {
        public int? ClienteId { get; set; }
        public string? ClienteNombre { get; set; }
        public string FormaPago { get; set; } = "Efectivo";
        public string Estado { get; set; } = "Pagada";
        public decimal MontoPagado { get; set; } = 0;
        public DateTime? FechaVencimiento { get; set; }
        public string? Notas { get; set; }
 








       public List<DetalleVentaCreateDTO> Detalles { get; set; } = new();
    }

    public class DetalleVentaCreateDTO
    {
        public int ProductoId { get; set; }
        public decimal Cantidad { get; set; }
 






       public decimal? Descuento { get; set; }
        public string? TipoDescuento { get; set; }
    }

    public class RegistrarPagoDTO
    {
 





       public decimal Monto { get; set; }
        public string FormaPago { get; set; } = "Efectivo";
        public string? Referencia { get; set; }
        public string? Notas { get; set; }
    }

 





   public class CancelarVentaDTO
    {
        public string Motivo { get; set; } = string.Empty;
        public bool DevolverStock { get; set; } = true;
        public bool ReembolsarDinero { get; set; } = false;
 




       public string? TipoCancelacion { get; set; } = "Cancelada";
    }
}
