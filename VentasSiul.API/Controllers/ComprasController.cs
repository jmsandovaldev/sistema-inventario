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
    [Authorize]
    public class ComprasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;

        public ComprasController(ApplicationDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Almacenista")]
        public async Task<IActionResult> GetAll()
        {
            var compras = await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Detalles).ThenInclude(d => d.Producto)
                .Where(c => c.Activo)
                .OrderByDescending(c => c.Fecha)
                .Select(c => new CompraDTO
                {
                    Id = c.Id,
                    Folio = c.Folio,
                    Fecha = c.Fecha,
                    ProveedorId = c.ProveedorId,
                    ProveedorNombre = c.Proveedor != null ? c.Proveedor.Nombre : "",
                    TipoDocumento = c.TipoDocumento.ToString(),
                    NumeroDocumento = c.NumeroDocumento,
                    Subtotal = c.Subtotal,
                    Total = c.Total,
                    Estado = c.Estado,
                    Detalles = c.Detalles.Select(d => new DetalleCompraDTO
                    {
                        ProductoId = d.ProductoId,
                        ProductoNombre = d.Producto != null ? d.Producto.Nombre : "",
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario,
                        Subtotal = d.Subtotal
                    }).ToList()
                })
                .ToListAsync();

            return Ok(compras);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador,Almacenista")]
        public async Task<IActionResult> GetById(int id)
        {
            var compra = await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Detalles).ThenInclude(d => d.Producto)
                .Where(c => c.Id == id)
                .Select(c => new CompraDTO
                {
                    Id = c.Id,
                    Folio = c.Folio,
                    Fecha = c.Fecha,
                    ProveedorId = c.ProveedorId,
                    ProveedorNombre = c.Proveedor != null ? c.Proveedor.Nombre : "",
                    TipoDocumento = c.TipoDocumento.ToString(),
                    NumeroDocumento = c.NumeroDocumento,
                    Subtotal = c.Subtotal,
                    Total = c.Total,
                    Estado = c.Estado,
                    Detalles = c.Detalles.Select(d => new DetalleCompraDTO
                    {
                        ProductoId = d.ProductoId,
                        ProductoNombre = d.Producto != null ? d.Producto.Nombre : "",
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario,
                        Subtotal = d.Subtotal
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (compra == null)
                return NotFound(new { message = "Compra no encontrada" });

            return Ok(compra);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador,Almacenista")]
        public async Task<IActionResult> Create([FromBody] CompraCreateDTO dto)
        {
            if (dto.Detalles == null || dto.Detalles.Count == 0)
                return BadRequest(new { message = "La compra debe tener al menos un producto" });

            var proveedor = await _context.Proveedores.FindAsync(dto.ProveedorId);
            if (proveedor == null)
                return BadRequest(new { message = "El proveedor no existe" });

            if (!Enum.TryParse<TipoDocumento>(dto.TipoDocumento, true, out var tipoDoc))
                return BadRequest(new { message = "Tipo de documento invalido. Use: Nota o Factura" });

            // Generar folio
            var año = DateTime.Now.Year;
            var mes = DateTime.Now.Month;
            var consecutivo = await _context.Consecutivos
                .FirstOrDefaultAsync(c => c.TipoDocumento == "Compra" && c.Año == año && c.Mes == mes);

            int ultimo = 0;
            if (consecutivo == null)
            {
                consecutivo = new Consecutivo
                {
                    TipoDocumento = "Compra",
                    Año = año,
                    Mes = mes,
                    UltimoConsecutivo = 1,
                    Activo = true
                };
                _context.Consecutivos.Add(consecutivo);
                ultimo = 1;
            }
            else
            {
                consecutivo.UltimoConsecutivo++;
                ultimo = consecutivo.UltimoConsecutivo;
            }

            var folio = $"C-{año.ToString().Substring(2)}{mes:D2}-{ultimo:D6}";

            var compra = new Compra
            {
                Folio = folio,
                Fecha = DateTime.Now,
                ProveedorId = dto.ProveedorId,
                TipoDocumento = tipoDoc,
                NumeroDocumento = dto.NumeroDocumento,
                Estado = "Recibida",
                Activo = true,
                FechaCreacion = DateTime.Now
            };

            decimal subtotal = 0;
            foreach (var detalleDto in dto.Detalles)
            {
                var producto = await _context.Productos.FindAsync(detalleDto.ProductoId);
                if (producto == null)
                    return BadRequest(new { message = $"Producto {detalleDto.ProductoId} no existe" });

                var subtotalDetalle = detalleDto.PrecioUnitario * detalleDto.Cantidad;

                compra.Detalles.Add(new DetalleCompra
                {
                    ProductoId = producto.Id,
                    Cantidad = detalleDto.Cantidad,
                    PrecioUnitario = detalleDto.PrecioUnitario,
                    Subtotal = subtotalDetalle,
                    Activo = true
                });

                subtotal += subtotalDetalle;

                // Actualizar stock
                producto.Stock += (int)detalleDto.Cantidad;
                producto.FechaActualizacion = DateTime.Now;
            }

            compra.Subtotal = subtotal;
            compra.Total = subtotal;

            _context.Compras.Add(compra);
            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Crear", "Compra", compra.Id,
                datosNuevos: System.Text.Json.JsonSerializer.Serialize(new
                {
                    compra.Id,
                    compra.Folio,
                    compra.Total
                }));

            return CreatedAtAction(nameof(GetById), new { id = compra.Id }, new { id = compra.Id, folio = compra.Folio });
        }
    }
}