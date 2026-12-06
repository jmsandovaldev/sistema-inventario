using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VentasSiul.API.Data;
using VentasSiul.API.Services;
using VentasSiul.Models.DTOs;
using VentasSiul.Models.Entities;

namespace VentasSiul.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProveedoresController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;

        public ProveedoresController(ApplicationDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var proveedores = await _context.Proveedores
                .Where(p => p.Activo)
                .Select(p => new ProveedorDTO
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    RazonSocial = p.RazonSocial,
                    Rfc = p.Rfc,
                    Telefono = p.Telefono,
                    Email = p.Email,
                    Direccion = p.Direccion,
                    Contacto = p.Contacto,
                    Activo = p.Activo,
                    FechaCreacion = p.FechaCreacion,
                    CantidadCompras = p.Compras.Count
                })
                .ToListAsync();

            return Ok(proveedores);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var proveedor = await _context.Proveedores
                .Where(p => p.Id == id)
                .Select(p => new ProveedorDTO
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    RazonSocial = p.RazonSocial,
                    Rfc = p.Rfc,
                    Telefono = p.Telefono,
                    Email = p.Email,
                    Direccion = p.Direccion,
                    Contacto = p.Contacto,
                    Activo = p.Activo,
                    FechaCreacion = p.FechaCreacion,
                    CantidadCompras = p.Compras.Count
                })
                .FirstOrDefaultAsync();

            if (proveedor == null)
                return NotFound(new { message = "Proveedor no encontrado" });

            return Ok(proveedor);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador,Almacenista")]
        public async Task<IActionResult> Create([FromBody] ProveedorCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var proveedor = new Proveedor
            {
                Nombre = dto.Nombre,
                RazonSocial = dto.RazonSocial,
                Rfc = dto.Rfc,
                Telefono = dto.Telefono,
                Email = dto.Email,
                Direccion = dto.Direccion,
                Contacto = dto.Contacto,
                Activo = true,
                FechaCreacion = DateTime.Now
            };

            _context.Proveedores.Add(proveedor);
            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Crear", "Proveedor", proveedor.Id,
                datosNuevos: System.Text.Json.JsonSerializer.Serialize(new
                {
                    proveedor.Id,
                    proveedor.Nombre,
                    proveedor.Telefono
                }));

            return CreatedAtAction(nameof(GetById), new { id = proveedor.Id }, new { id = proveedor.Id });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador,Almacenista")]
        public async Task<IActionResult> Update(int id, [FromBody] ProveedorUpdateDTO dto)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null)
                return NotFound(new { message = "Proveedor no encontrado" });

            proveedor.Nombre = dto.Nombre;
            proveedor.RazonSocial = dto.RazonSocial;
            proveedor.Rfc = dto.Rfc;
            proveedor.Telefono = dto.Telefono;
            proveedor.Email = dto.Email;
            proveedor.Direccion = dto.Direccion;
            proveedor.Contacto = dto.Contacto;

            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Editar", "Proveedor", proveedor.Id);

            return Ok(new { message = "Proveedor actualizado" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null)
                return NotFound(new { message = "Proveedor no encontrado" });

            proveedor.Activo = false;
            proveedor.FechaBaja = DateTime.Now;
            proveedor.MotivoBaja = "Eliminado por administrador";

            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Desactivar", "Proveedor", proveedor.Id);

            return NoContent();
        }
    }
}