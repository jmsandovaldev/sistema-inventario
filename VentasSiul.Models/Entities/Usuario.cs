using System;
using VentasSiul.Models.Enums;

namespace VentasSiul.Models.Entities
{
    public class Usuario : EntidadBase
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string? Email { get; set; }
        public RolUsuario Rol { get; set; } = RolUsuario.Vendedor;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? UltimoAcceso { get; set; }
    }
}
