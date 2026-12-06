using System.Text.Json;
using VentasSiul.API.Data;
using VentasSiul.Models.Entities;

namespace VentasSiul.API.Services
{
    public class AuditService : IAuditService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<AuditService> _logger;

        public AuditService(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor,
            ILogger<AuditService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public async Task RegistrarAsync(string accion, string entidad, int? entidadId,
            string? datosAnteriores = null, string? datosNuevos = null,
            bool exitoso = true, string? mensajeError = null)
        {
            try
            {
                var httpContext = _httpContextAccessor.HttpContext;
                var usuarioId = ObtenerUsuarioId();
                var usuarioNombre = httpContext?.User?.Identity?.Name;

                var auditLog = new AuditLog
                {
                    UsuarioId = usuarioId,
                    UsuarioNombre = usuarioNombre,
                    Accion = accion,
                    Entidad = entidad,
                    EntidadId = entidadId,
                    DatosAnteriores = datosAnteriores,
                    DatosNuevos = datosNuevos,
                    DireccionIP = ObtenerIP(),
                    UserAgent = httpContext?.Request.Headers["User-Agent"].ToString(),
                    Endpoint = $"{httpContext?.Request.Method} {httpContext?.Request.Path}",
                    Exitoso = exitoso,
                    MensajeError = mensajeError,
                    Fecha = DateTime.Now
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // No queremos que un fallo de auditoría rompa la operación principal
                _logger.LogError(ex, "Error al registrar auditoría");
            }
        }

        public async Task RegistrarLoginAsync(string usuario, int? usuarioId, bool exitoso,
            string? razonFallo = null, string? tokenJWT = null)
        {
            try
            {
                var httpContext = _httpContextAccessor.HttpContext;

                var loginAttempt = new LoginAttempt
                {
                    Usuario = usuario,
                    UsuarioId = usuarioId,
                    Exitoso = exitoso,
                    RazonFallo = razonFallo,
                    DireccionIP = ObtenerIP(),
                    UserAgent = httpContext?.Request.Headers["User-Agent"].ToString(),
                    Dispositivo = DetectarDispositivo(httpContext?.Request.Headers["User-Agent"].ToString()),
                    Fecha = DateTime.Now,
                    TokenJWT = tokenJWT,
                    FechaExpiracionToken = exitoso ? DateTime.Now.AddMinutes(120) : null
                };

                _context.LoginAttempts.Add(loginAttempt);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar intento de login");
            }
        }

        private int? ObtenerUsuarioId()
        {
            var claim = _httpContextAccessor.HttpContext?.User?
                .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

            if (claim != null && int.TryParse(claim.Value, out int id))
                return id;

            return null;
        }

        private string? ObtenerIP()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null) return null;

            // Considerar proxies
            var forwardedFor = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
                return forwardedFor.Split(',')[0].Trim();

            return httpContext.Connection.RemoteIpAddress?.ToString();
        }

        private static string DetectarDispositivo(string? userAgent)
        {
            if (string.IsNullOrEmpty(userAgent)) return "Desconocido";

            userAgent = userAgent.ToLower();

            if (userAgent.Contains("mobile") || userAgent.Contains("android") || userAgent.Contains("iphone"))
                return "Móvil";
            if (userAgent.Contains("tablet") || userAgent.Contains("ipad"))
                return "Tablet";

            return "Escritorio";
        }
    }
}