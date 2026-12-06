using System.Globalization;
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
    public class CategoriasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;

        public CategoriasController(ApplicationDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categorias = await _context.Categorias
                .Where(c => c.Activo)
                .Select(c => new CategoriaDTO
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    Descripcion = c.Descripcion,
                    Activo = c.Activo,
                    FechaCreacion = c.FechaCreacion,
                    CantidadProductos = c.Productos.Count
                })
                .ToListAsync();

            return Ok(categorias);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var categoria = await _context.Categorias
                .Where(c => c.Id == id)
                .Select(c => new CategoriaDTO
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    Descripcion = c.Descripcion,
                    Activo = c.Activo,
                    FechaCreacion = c.FechaCreacion,
                    CantidadProductos = c.Productos.Count
                })
                .FirstOrDefaultAsync();

            if (categoria == null)
                return NotFound(new { message = "Categoria no encontrada" });

            return Ok(categoria);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create([FromBody] CategoriaCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var nombreFormateado = CultureInfo.CurrentCulture.TextInfo
                .ToTitleCase(dto.Nombre.Trim().ToLower());

            var categoriaExistente = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Nombre.ToLower() == nombreFormateado.ToLower());

            if (categoriaExistente != null && categoriaExistente.Activo)
                return BadRequest(new { message = "Ya existe una categoría activa con ese nombre" });

            if (categoriaExistente != null && !categoriaExistente.Activo)
            {
                categoriaExistente.Activo = true;
                categoriaExistente.Descripcion = dto.Descripcion?.Trim();
                categoriaExistente.FechaBaja = null;
                categoriaExistente.MotivoBaja = null;
                categoriaExistente.FechaActualizacion = DateTime.Now;

                await _context.SaveChangesAsync();

                await _auditService.RegistrarAsync(
                    "Reactivar", "Categoria", categoriaExistente.Id);

                return Ok(new { id = categoriaExistente.Id, message = "Categoría reactivada" });
            }

            var nuevaCategoria = new Categoria
            {
                Nombre = nombreFormateado,
                Descripcion = dto.Descripcion?.Trim(),
                Activo = true,
                FechaCreacion = DateTime.Now
            };

            _context.Categorias.Add(nuevaCategoria);
            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Crear", "Categoria", nuevaCategoria.Id,
                datosNuevos: System.Text.Json.JsonSerializer.Serialize(new
                {
                    nuevaCategoria.Id,
                    nuevaCategoria.Nombre,
                    nuevaCategoria.Descripcion
                }));

            return CreatedAtAction(nameof(GetById), new { id = nuevaCategoria.Id }, new { id = nuevaCategoria.Id });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoriaUpdateDTO dto)
        {
            var existente = await _context.Categorias.FindAsync(id);
            if (existente == null)
                return NotFound(new { message = "Categoría no encontrada" });

            var nombreFormateado = CultureInfo.CurrentCulture.TextInfo
                .ToTitleCase(dto.Nombre.Trim().ToLower());

            var nombreDuplicado = await _context.Categorias
                .AnyAsync(c => c.Id != id && c.Nombre.ToLower() == nombreFormateado.ToLower());

            if (nombreDuplicado)
                return BadRequest(new { message = "Ya existe otra categoría con ese nombre" });

            existente.Nombre = nombreFormateado;
            existente.Descripcion = dto.Descripcion?.Trim();
            existente.FechaActualizacion = DateTime.Now;

            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Editar", "Categoria", existente.Id);

            return Ok(new { message = "Categoría actualizada" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
                return NotFound(new { message = "Categoria no encontrada" });

            categoria.Activo = false;
            categoria.FechaBaja = DateTime.Now;
            categoria.MotivoBaja = "Eliminada por administrador";

            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Desactivar", "Categoria", categoria.Id);

            return NoContent();
        }
    }
}