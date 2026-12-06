using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VentasSiul.API.Data;

namespace VentasSiul.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class AuditoriaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuditoriaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs(
            [FromQuery] DateTime? fechaInicio = null,
            [FromQuery] DateTime? fechaFin = null,
            [FromQuery] string? entidad = null,
            [FromQuery] string? accion = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            var query = _context.AuditLogs.AsQueryable();

            if (fechaInicio.HasValue)
                query = query.Where(a => a.Fecha >= fechaInicio.Value);
            if (fechaFin.HasValue)
                query = query.Where(a => a.Fecha <= fechaFin.Value);
            if (!string.IsNullOrEmpty(entidad))
                query = query.Where(a => a.Entidad == entidad);
            if (!string.IsNullOrEmpty(accion))
                query = query.Where(a => a.Accion == accion);

            var total = await query.CountAsync();

            var logs = await query
                .OrderByDescending(a => a.Fecha)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new
                {
                    a.Id,
                    a.UsuarioId,
                    a.UsuarioNombre,
                    a.RolUsuario,
                    a.Accion,
                    a.Entidad,
                    a.EntidadId,
                    a.DireccionIP,
                    a.Exitoso,
                    a.MensajeError,
                    a.Fecha
                })
                .ToListAsync();

            return Ok(new
            {
                Total = total,
                Pagina = page,
                TamañoPagina = pageSize,
                TotalPaginas = (int)Math.Ceiling((double)total / pageSize),
                Logs = logs
            });
        }

        [HttpGet("login-attempts")]
        public async Task<IActionResult> GetLoginAttempts(
            [FromQuery] DateTime? fechaInicio = null,
            [FromQuery] DateTime? fechaFin = null,
            [FromQuery] string? usuario = null,
            [FromQuery] bool? exitoso = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            var query = _context.LoginAttempts.AsQueryable();

            if (fechaInicio.HasValue)
                query = query.Where(l => l.Fecha >= fechaInicio.Value);
            if (fechaFin.HasValue)
                query = query.Where(l => l.Fecha <= fechaFin.Value);
            if (!string.IsNullOrEmpty(usuario))
                query = query.Where(l => l.Usuario.Contains(usuario));
            if (exitoso.HasValue)
                query = query.Where(l => l.Exitoso == exitoso.Value);

            var total = await query.CountAsync();

            var intentos = await query
                .OrderByDescending(l => l.Fecha)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new
                {
                    l.Id,
                    l.Usuario,
                    l.UsuarioId,
                    l.Exitoso,
                    l.RazonFallo,
                    l.DireccionIP,
                    l.Dispositivo,
                    l.Fecha,
                    l.SesionCerrada,
                    l.FechaCierreSesion
                })
                .ToListAsync();

            return Ok(new
            {
                Total = total,
                Pagina = page,
                Intentos = intentos
            });
        }

        [HttpGet("estadisticas")]
        public async Task<IActionResult> GetEstadisticas()
        {
            var hoy = DateTime.Today;

            var estadisticas = new
            {
                TotalLogs = await _context.AuditLogs.CountAsync(),
                LogsHoy = await _context.AuditLogs.CountAsync(a => a.Fecha >= hoy),
                TotalIntentos = await _context.LoginAttempts.CountAsync(),
                IntentosHoy = await _context.LoginAttempts.CountAsync(l => l.Fecha >= hoy),
                IntentosExitososHoy = await _context.LoginAttempts.CountAsync(l => l.Fecha >= hoy && l.Exitoso),
                IntentosFallidosHoy = await _context.LoginAttempts.CountAsync(l => l.Fecha >= hoy && !l.Exitoso)
            };

            return Ok(estadisticas);
        }
    }
}