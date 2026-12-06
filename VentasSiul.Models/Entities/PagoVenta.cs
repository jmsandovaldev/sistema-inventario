using System;
using VentasSiul.Models.Enums;

namespace VentasSiul.Models.Entities
{
    public class PagoVenta : EntidadBase
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public Venta? Venta { get; set; }
        public decimal Monto { get; set; }
        public FormaPago FormaPago { get; set; }
        public string? Referencia { get; set; }
        public string? Notas { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public int? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
    }
}
