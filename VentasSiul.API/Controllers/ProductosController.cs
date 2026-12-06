using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VentasSiul.API.Data;
using VentasSiul.API.Services;
using VentasSiul.Models.DTOs;
using VentasSiul.Models.Entities;
using VentasSiul.Models.Enums;
using Microsoft.AspNetCore.Hosting;

namespace VentasSiul.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;
        private readonly IWebHostEnvironment _env;

        public ProductosController(
            ApplicationDbContext context,
            IAuditService auditService,
            IWebHostEnvironment env)
        {
            _context = context;
            _auditService = auditService;
            _env = env;
        }

        [HttpPost("upload-image")]
        [Authorize(Roles = "Administrador,Almacenista")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "No se envio ninguna imagen" });

            // Validar extensiones
            var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!extensionesPermitidas.Contains(extension))
                return BadRequest(new { message = "Formato no permitido. Use: jpg, jpeg, png, gif, webp" });

            // Validar tamano (max 5 MB)
            if (file.Length > 5 * 1024 * 1024)
                return BadRequest(new { message = "La imagen no debe superar 5 MB" });

            // Generar nombre unico
            var nombreArchivo = $"{Guid.NewGuid()}{extension}";
            var carpeta = Path.Combine(_env.WebRootPath, "imagenes", "productos");

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            var rutaCompleta = Path.Combine(carpeta, nombreArchivo);

            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var urlRelativa = $"/imagenes/productos/{nombreArchivo}";

            return Ok(new { imagenUrl = urlRelativa });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Activo && p.Estado != EstadoProducto.Descontinuado)
                .Select(p => new ProductoDTO
                {
                    Id = p.Id,
                    CodigoBarras = p.CodigoBarras,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    CategoriaId = p.CategoriaId,
                    CategoriaNombre = p.Categoria != null ? p.Categoria.Nombre : null,
                    Tipo = (int)p.Tipo,
                    UnidadVenta = p.UnidadVenta,
                    UnidadBase = p.UnidadBase,
                    FactorConversion = p.FactorConversion,
                    PrecioCompra = p.PrecioCompra,
                    PrecioVenta = p.PrecioVenta,
                    PrecioMayoreo = p.PrecioMayoreo,
                    CantidadMinMayoreo = p.CantidadMinMayoreo,
                    Stock = p.Stock,
                    StockMinimo = p.StockMinimo,
                    StockMaximo = p.StockMaximo,
                    Pasillo = p.Pasillo,
                    Estante = p.Estante,
                    Nivel = p.Nivel,
                    ImagenUrl = p.ImagenUrl,
                    Estado = (int)p.Estado,
                    Activo = p.Activo,
                    FechaCreacion = p.FechaCreacion
                })
                .ToListAsync();

            return Ok(productos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Id == id)
                .Select(p => new ProductoDTO
                {
                    Id = p.Id,
                    CodigoBarras = p.CodigoBarras,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    CategoriaId = p.CategoriaId,
                    CategoriaNombre = p.Categoria != null ? p.Categoria.Nombre : null,
                    Tipo = (int)p.Tipo,
                    UnidadVenta = p.UnidadVenta,
                    UnidadBase = p.UnidadBase,
                    FactorConversion = p.FactorConversion,
                    PrecioCompra = p.PrecioCompra,
                    PrecioVenta = p.PrecioVenta,
                    PrecioMayoreo = p.PrecioMayoreo,
                    CantidadMinMayoreo = p.CantidadMinMayoreo,
                    Stock = p.Stock,
                    StockMinimo = p.StockMinimo,
                    StockMaximo = p.StockMaximo,
                    Pasillo = p.Pasillo,
                    Estante = p.Estante,
                    Nivel = p.Nivel,
                    Estado = (int)p.Estado,
                    Activo = p.Activo,
                    FechaCreacion = p.FechaCreacion
                })
                .FirstOrDefaultAsync();

            if (producto == null)
                return NotFound(new { message = "Producto no encontrado" });

            return Ok(producto);
        }

        [HttpGet("codigo/{codigo}")]
        public async Task<IActionResult> GetByCodigo(string codigo)
        {
            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.CodigoBarras == codigo && p.Activo)
                .Select(p => new ProductoDTO
                {
                    Id = p.Id,
                    CodigoBarras = p.CodigoBarras,
                    Nombre = p.Nombre,
                    CategoriaId = p.CategoriaId,
                    CategoriaNombre = p.Categoria != null ? p.Categoria.Nombre : null,
                    Tipo = (int)p.Tipo,
                    UnidadVenta = p.UnidadVenta,
                    PrecioVenta = p.PrecioVenta,
                    PrecioMayoreo = p.PrecioMayoreo,
                    CantidadMinMayoreo = p.CantidadMinMayoreo,
                    Stock = p.Stock,
                    Estado = (int)p.Estado,
                    Activo = p.Activo
                })
                .FirstOrDefaultAsync();

            if (producto == null)
                return NotFound(new { message = "Producto no encontrado" });

            return Ok(producto);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador,Almacenista")]
        public async Task<IActionResult> Create([FromBody] ProductoCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var categoriaExiste = await _context.Categorias
                .AnyAsync(c => c.Id == dto.CategoriaId && c.Activo);

            if (!categoriaExiste)
                return BadRequest(new { message = "La categoria no existe" });

            var producto = new Producto
            {
                CodigoBarras = dto.CodigoBarras,
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                CategoriaId = dto.CategoriaId,
                Tipo = (TipoItem)dto.Tipo,
                UnidadVenta = dto.UnidadVenta,
                UnidadBase = dto.UnidadBase,
                FactorConversion = dto.FactorConversion,
                PrecioCompra = dto.PrecioCompra,
                PrecioVenta = dto.PrecioVenta,
                PrecioMayoreo = dto.PrecioMayoreo,
                CantidadMinMayoreo = dto.CantidadMinMayoreo,
                Stock = dto.Stock,
                StockMinimo = dto.StockMinimo,
                StockMaximo = dto.StockMaximo,
                Pasillo = dto.Pasillo,
                Estante = dto.Estante,
                Nivel = dto.Nivel,
                ImagenUrl = dto.ImagenUrl,
                Estado = EstadoProducto.Activo,
                Activo = true,
                FechaCreacion = DateTime.Now
            };

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Crear", "Producto", producto.Id,
                datosNuevos: System.Text.Json.JsonSerializer.Serialize(new
                {
                    producto.Id,
                    producto.CodigoBarras,
                    producto.Nombre,
                    producto.PrecioVenta
                }));

            return CreatedAtAction(nameof(GetById), new { id = producto.Id }, new { id = producto.Id });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador,Almacenista")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductoUpdateDTO dto)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
                return NotFound(new { message = "Producto no encontrado" });

            producto.CodigoBarras = dto.CodigoBarras;
            producto.Nombre = dto.Nombre;
            producto.Descripcion = dto.Descripcion;
            producto.CategoriaId = dto.CategoriaId;
            producto.Tipo = (TipoItem)dto.Tipo;
            producto.UnidadVenta = dto.UnidadVenta;
            producto.UnidadBase = dto.UnidadBase;
            producto.FactorConversion = dto.FactorConversion;
            producto.PrecioCompra = dto.PrecioCompra;
            producto.PrecioVenta = dto.PrecioVenta;
            producto.PrecioMayoreo = dto.PrecioMayoreo;
            producto.CantidadMinMayoreo = dto.CantidadMinMayoreo;
            producto.Stock = dto.Stock;
            producto.StockMinimo = dto.StockMinimo;
            producto.StockMaximo = dto.StockMaximo;
            producto.Pasillo = dto.Pasillo;
            producto.Estante = dto.Estante;
            producto.Nivel = dto.Nivel;
            producto.ImagenUrl = dto.ImagenUrl;
            producto.Estado = (EstadoProducto)dto.Estado;
            producto.FechaActualizacion = DateTime.Now;

            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Editar", "Producto", producto.Id);

            return Ok(new { message = "Producto actualizado" });
        }

        [HttpPatch("{id}/stock")]
        [Authorize(Roles = "Administrador,Almacenista")]
        public async Task<IActionResult> UpdateStock(int id, [FromBody] int cantidad)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
                return NotFound(new { message = "Producto no encontrado" });

            producto.Stock += cantidad;
            producto.FechaActualizacion = DateTime.Now;

            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "ActualizarStock", "Producto", producto.Id,
                datosNuevos: $"Stock: {producto.Stock}");

            return Ok(new { stock = producto.Stock });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
                return NotFound(new { message = "Producto no encontrado" });

            producto.Activo = false;
            producto.Estado = EstadoProducto.Descontinuado;
            producto.FechaBaja = DateTime.Now;
            producto.MotivoBaja = "Eliminado por administrador";
            producto.FechaActualizacion = DateTime.Now;

            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Desactivar", "Producto", producto.Id);

            return NoContent();
        }
    }
}