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
    public class ClientesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;

        public ClientesController(ApplicationDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clientes = await _context.Clientes
                .Where(c => c.Activo)
                .Select(c => new ClienteDTO
                {
                    Id = c.Id,
                    NombreCompleto = c.NombreCompleto,
                    Email = c.Email,
                    Telefono = c.Telefono,
                    Direccion = c.Direccion,
                    FechaRegistro = c.FechaRegistro,
                    Activo = c.Activo,
                    LimiteCredito = c.LimiteCredito,
                    CantidadVentas = c.Ventas.Count,
                    TotalComprado = c.Ventas.Sum(v => v.Total)
                })
                .ToListAsync();

            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cliente = await _context.Clientes
                .Where(c => c.Id == id)
                .Select(c => new ClienteDTO
                {
                    Id = c.Id,
                    NombreCompleto = c.NombreCompleto,
                    Email = c.Email,
                    Telefono = c.Telefono,
                    Direccion = c.Direccion,
                    FechaRegistro = c.FechaRegistro,
                    Activo = c.Activo,
                    LimiteCredito = c.LimiteCredito,
                    CantidadVentas = c.Ventas.Count,
                    TotalComprado = c.Ventas.Sum(v => v.Total)
                })
                .FirstOrDefaultAsync();

            if (cliente == null)
                return NotFound(new { message = "Cliente no encontrado" });

            return Ok(cliente);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador,Vendedor")]
        public async Task<IActionResult> Create([FromBody] ClienteCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var cliente = new Cliente
            {
                NombreCompleto = dto.NombreCompleto,
                Email = dto.Email,
                Telefono = dto.Telefono,
                Direccion = dto.Direccion,
                LimiteCredito = dto.LimiteCredito,
                Notas = dto.Notas,
                Activo = true,
                FechaRegistro = DateTime.Now
            };

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Crear", "Cliente", cliente.Id,
                datosNuevos: System.Text.Json.JsonSerializer.Serialize(new
                {
                    cliente.Id,
                    cliente.NombreCompleto,
                    cliente.Telefono
                }));

            return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, new { id = cliente.Id });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador,Vendedor")]
        public async Task<IActionResult> Update(int id, [FromBody] ClienteUpdateDTO dto)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
                return NotFound(new { message = "Cliente no encontrado" });

            cliente.NombreCompleto = dto.NombreCompleto;
            cliente.Email = dto.Email;
            cliente.Telefono = dto.Telefono;
            cliente.Direccion = dto.Direccion;
            cliente.LimiteCredito = dto.LimiteCredito;
            cliente.Notas = dto.Notas;

            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Editar", "Cliente", cliente.Id);

            return Ok(new { message = "Cliente actualizado" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
                return NotFound(new { message = "Cliente no encontrado" });

            cliente.Activo = false;
            cliente.FechaBaja = DateTime.Now;
            cliente.MotivoBaja = "Eliminado por administrador";

            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Desactivar", "Cliente", cliente.Id);

            return NoContent();
        }
    }
}