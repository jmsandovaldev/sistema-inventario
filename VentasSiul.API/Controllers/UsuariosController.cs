using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VentasSiul.API.Data;
using VentasSiul.API.Services;
using VentasSiul.Models.DTOs;
using VentasSiul.Models.Entities;
using VentasSiul.Models.Enums;

namespace VentasSiul.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;

        public UsuariosController(ApplicationDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var usuarios = await _context.Usuarios
                .Where(u => u.Activo)
                .Select(u => new UsuarioDTO
                {
                    Id = u.Id,
                    Username = u.Username,
                    NombreCompleto = u.NombreCompleto,
                    Email = u.Email,
                    Rol = u.Rol.ToString(),
                    Activo = u.Activo,
                    FechaCreacion = u.FechaCreacion,
                    UltimoAcceso = u.UltimoAcceso
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var usuario = await _context.Usuarios
                .Where(u => u.Id == id)
                .Select(u => new UsuarioDTO
                {
                    Id = u.Id,
                    Username = u.Username,
                    NombreCompleto = u.NombreCompleto,
                    Email = u.Email,
                    Rol = u.Rol.ToString(),
                    Activo = u.Activo,
                    FechaCreacion = u.FechaCreacion,
                    UltimoAcceso = u.UltimoAcceso
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
                return NotFound(new { message = "Usuario no encontrado" });

            return Ok(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UsuarioCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existeUsername = await _context.Usuarios
                .AnyAsync(u => u.Username == dto.Username);

            if (existeUsername)
                return BadRequest(new { message = "El username ya existe" });

            if (!Enum.TryParse<RolUsuario>(dto.Rol, true, out var rol))
                return BadRequest(new { message = "Rol invalido. Use: Administrador, Vendedor, Almacenista" });

            var usuario = new Usuario
            {
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                NombreCompleto = dto.NombreCompleto,
                Email = dto.Email,
                Rol = rol,
                Activo = true,
                FechaCreacion = DateTime.Now
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Crear", "Usuario", usuario.Id,
                datosNuevos: System.Text.Json.JsonSerializer.Serialize(new
                {
                    usuario.Id,
                    usuario.Username,
                    usuario.NombreCompleto,
                    Rol = usuario.Rol.ToString()
                }));

            return CreatedAtAction(nameof(GetById), new { id = usuario.Id }, new { id = usuario.Id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UsuarioUpdateDTO dto)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound(new { message = "Usuario no encontrado" });

            if (!Enum.TryParse<RolUsuario>(dto.Rol, true, out var rol))
                return BadRequest(new { message = "Rol invalido" });

            usuario.NombreCompleto = dto.NombreCompleto;
            usuario.Email = dto.Email;
            usuario.Rol = rol;

            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Editar", "Usuario", usuario.Id);

            return Ok(new { message = "Usuario actualizado" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound(new { message = "Usuario no encontrado" });

            usuario.Activo = false;
            usuario.FechaBaja = DateTime.Now;
            usuario.MotivoBaja = "Eliminado por administrador";

            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Desactivar", "Usuario", usuario.Id);

            return NoContent();
        }
    }
}