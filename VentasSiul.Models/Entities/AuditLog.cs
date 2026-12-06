using System;

namespace VentasSiul.Models.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }
        public int? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public string? UsuarioNombre { get; set; }
        public string? RolUsuario { get; set; }
        public string Accion { get; set; } = string.Empty;
        public string Entidad { get; set; } = string.Empty;
        public int? EntidadId { get; set; }
        public string? DatosAnteriores { get; set; }
        public string? DatosNuevos { get; set; }
        public string? DireccionIP { get; set; }
        public string? UserAgent { get; set; }
        public string? Endpoint { get; set; }
        public bool Exitoso { get; set; } = true;
        public string? MensajeError { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}
