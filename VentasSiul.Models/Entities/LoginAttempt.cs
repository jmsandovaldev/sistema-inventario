using System;

namespace VentasSiul.Models.Entities
{
    public class LoginAttempt
    {
        public int Id { get; set; }

        // Usuario que intentó iniciar sesión
        public string Usuario { get; set; } = string.Empty;     // El username ingresado
        public int? UsuarioId { get; set; }                     // ID si el usuario existe
        public Usuario? UsuarioRelacionado { get; set; }

        // Resultado del intento
        public bool Exitoso { get; set; }
        public string? RazonFallo { get; set; }                 // "Contraseña incorrecta", "Usuario no existe", "Usuario inactivo"

        // Contexto del intento
        public string? DireccionIP { get; set; }
        public string? UserAgent { get; set; }
        public string? Dispositivo { get; set; }                // "Desktop", "Mobile", "Tablet"
        public string? Ubicacion { get; set; }                  // Ciudad/País (opcional, requiere geolocalización)

        // Fecha
        public DateTime Fecha { get; set; } = DateTime.Now;

        // Sesión (si fue exitoso)
        public string? TokenJWT { get; set; }                   // Para poder invalidar tokens
        public DateTime? FechaExpiracionToken { get; set; }
        public bool SesionCerrada { get; set; } = false;
        public DateTime? FechaCierreSesion { get; set; }
    }
}