using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using VentasSiul.API.Data;
using VentasSiul.API.Services;
using VentasSiul.Models.DTOs;
using VentasSiul.Models.Entities;
using VentasSiul.Models.Enums;

namespace VentasSiul.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IAuditService _auditService;

        public AuthController(
            ApplicationDbContext context,
            IConfiguration configuration,
            IAuditService auditService)
        {
            _context = context;
            _configuration = configuration;
            _auditService = auditService;
        }

 









       [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO dto)
        {
            if (string.IsNullOrEmpty(dto.Usuario) || string.IsNullOrEmpty(dto.Password))
                return BadRequest(new { message = "Usuario y contrasena son requeridos" });

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Username == dto.Usuario && u.Activo);

            if (usuario == null)
            {
                await _auditService.RegistrarLoginAsync(dto.Usuario, null, false, "Usuario no existe");
                return Unauthorized(new { message = "Usuario o contrasena incorrectos" });
            }

            if (!VerificarPassword(dto.Password, usuario.PasswordHash))
            {
 

















               await _auditService.RegistrarLoginAsync(dto.Usuario, usuario.Id, false, "Contrasena incorrecta");
                return Unauthorized(new { message = "Usuario o contrasena incorrectos" });
            }

            var token = GenerarToken(usuario);

            usuario.UltimoAcceso = DateTime.Now;
            await _context.SaveChangesAsync();

            await _auditService.RegistrarLoginAsync(dto.Usuario, usuario.Id, true, null, token);

 










           return Ok(new LoginResponseDTO
            {
                Token = token,
                Usuario = usuario.Username,
                NombreCompleto = usuario.NombreCompleto,
                Rol = usuario.Rol.ToString(),
                ExpiraEn = DateTime.Now.AddMinutes(120)
            });
  







      }

        private static bool VerificarPassword(string password, string passwordHash)
        {
            return !string.IsNullOrWhiteSpace(passwordHash)
                && BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }








        private string GenerarToken(Usuario usuario)
        {
            var signingKey = _configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(signingKey))
                throw new InvalidOperationException("Falta configurar la clave de firma JWT en Jwt:Key.");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(signingKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);







            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Username),
 




               new Claim(ClaimTypes.Role, usuario.Rol.ToString()),
                new Claim("NombreCompleto", usuario.NombreCompleto)
            };

            var token = new JwtSecurityToken(
 




               issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(120),
 



               signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
 



       }
    }
}
