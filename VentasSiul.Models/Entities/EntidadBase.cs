using System;

namespace VentasSiul.Models.Entities
{
    public abstract class EntidadBase
    {
        public bool Activo { get; set; } = true;
        public DateTime? FechaBaja { get; set; }
        public int? UsuarioBajaId { get; set; }
        public string? MotivoBaja { get; set; }
    }
}
