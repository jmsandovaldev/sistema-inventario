using System;
using System.Collections.Generic;
using VentasSiul.Models.Enums;

namespace VentasSiul.Models.Entities
{
    public class Venta : EntidadBase
    {
        public int Id { get; set; }
        public string Folio { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.Now;

        public int? ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public string? ClienteNombre { get; set; }

        public decimal Subtotal { get; set; }
        public decimal DescuentoTotal { get; set; }
        public decimal Total { get; set; }

        public decimal MontoPagado { get; set; } = 0;
        public decimal SaldoPendiente { get; set; } = 0;

        public EstadoVenta Estado { get; set; } = EstadoVenta.Pendiente;
    
        public FormaPago FormaPagoVenta { get; set; } = FormaPago.Efectivo;

        public DateTime? FechaPagoCompleto { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public DateTime? FechaEntrega { get; set; }

        public bool EstaFacturada { get; set; } = false;

        public string? Notas { get; set; }
        public string? MotivoCancelacion { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaActualizacion { get; set; }

        public List<DetalleVenta> Detalles { get; set; } = new();
        public List<PagoVenta> Pagos { get; set; } = new();
        public List<Factura> Facturas { get; set; } = new();
    }
}