using System;
using VentasSiul.Models.Enums;

namespace VentasSiul.Models.Entities
{
    public class Factura : EntidadBase
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public Venta? Venta { get; set; }
        
        public string Folio { get; set; } = string.Empty;
        public string Serie { get; set; } = "F";
        public DateTime FechaFacturacion { get; set; } = DateTime.Now;
        
        public string RFC { get; set; } = string.Empty;
        public string RazonSocial { get; set; } = string.Empty;
        public string RegimenFiscal { get; set; } = string.Empty;
        public string UsoCFDI { get; set; } = string.Empty;
        public string CodigoPostalFiscal { get; set; } = string.Empty;
        
        public MetodoPago MetodoPago { get; set; } = MetodoPago.PUE;
        public string FormaPagoSat { get; set; } = "01";
        
        public decimal BaseGravable { get; set; }
        public decimal Iva { get; set; }
        public decimal Total { get; set; }
        
        public string? FolioFiscal { get; set; }
        public DateTime? FechaTimbrado { get; set; }
        public string? XmlUrl { get; set; }
        public string? PdfUrl { get; set; }
        public EstadoSAT? EstadoSAT { get; set; }
        public string? MotivoCancelacion { get; set; }
        public DateTime? FechaCancelacion { get; set; }
        
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaActualizacion { get; set; }
    }
}

















