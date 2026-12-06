namespace VentasSiul.Models.DTOs
{
    public class FacturaDTO
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public string VentaFolio { get; set; } = string.Empty;
        public string Folio { get; set; } = string.Empty;
        public string Serie { get; set; } = "F";
        public DateTime FechaFacturacion { get; set; }
        public string RFC { get; set; } = string.Empty;
        public string RazonSocial { get; set; } = string.Empty;
        public string RegimenFiscal { get; set; } = string.Empty;
        public string UsoCFDI { get; set; } = string.Empty;
        public string CodigoPostalFiscal { get; set; } = string.Empty;
        public string MetodoPago { get; set; } = string.Empty;
        public string FormaPagoSat { get; set; } = "01";
        public decimal BaseGravable { get; set; }
        public decimal Iva { get; set; }
        public decimal Total { get; set; }
        public string? FolioFiscal { get; set; }
        public DateTime? FechaTimbrado { get; set; }
        public string? XmlUrl { get; set; }
        public string? PdfUrl { get; set; }
        public string? EstadoSAT { get; set; }
        public string? MotivoCancelacion { get; set; }
        public DateTime? FechaCancelacion { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
    }

    public class FacturaCreateDTO
    {
 










       public int VentaId { get; set; }
        public string RFC { get; set; } = string.Empty;
        public string RazonSocial { get; set; } = string.Empty;
        public string RegimenFiscal { get; set; } = string.Empty;
        public string UsoCFDI { get; set; } = string.Empty;
        public string CodigoPostalFiscal { get; set; } = string.Empty;
        public string MetodoPago { get; set; } = "PUE";
        public string FormaPagoSat { get; set; } = "01";
    }

    public class CancelarFacturaDTO
    {
 











       public string Motivo { get; set; } = string.Empty;
    }
}
