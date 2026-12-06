using System;
using System.Collections.Generic;

namespace VentasSiul.Models.Entities
{
    public class Proveedor : EntidadBase
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? RazonSocial { get; set; }
        public string? Rfc { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public string? Direccion { get; set; }
        public string? Contacto { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        
        public List<Compra> Compras { get; set; } = new();
    }
}
