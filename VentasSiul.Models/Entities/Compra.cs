using System;
using System.Collections.Generic;
using VentasSiul.Models.Enums;

namespace VentasSiul.Models.Entities
{
    public class Compra : EntidadBase
    {
        public int Id { get; set; }
        public string Folio { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.Now;
        
        public int ProveedorId { get; set; }
        public Proveedor? Proveedor { get; set; }
        
        public TipoDocumento TipoDocumento { get; set; } = TipoDocumento.Nota;
        public string? NumeroDocumento { get; set; }
        
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
        
        public string Estado { get; set; } = "Recibida";
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaActualizacion { get; set; }

        public List<DetalleCompra> Detalles { get; set; } = new();
    }
}
