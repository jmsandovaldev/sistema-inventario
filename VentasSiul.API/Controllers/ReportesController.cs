using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VentasSiul.API.Data;
using VentasSiul.Models.DTOs;
using VentasSiul.Models.Enums;

namespace VentasSiul.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("ventas")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ReporteVentas(
            [FromQuery] DateTime? fechaInicio = null,
            [FromQuery] DateTime? fechaFin = null)
        {
            var inicio = fechaInicio ?? DateTime.Now.AddMonths(-1);
            var fin = fechaFin ?? DateTime.Now;

            var ventas = await _context.Ventas
                .Include(v => v.Detalles).ThenInclude(d => d.Producto)
                .Where(v => v.Fecha >= inicio && v.Fecha <= fin &&
                           v.Estado == EstadoVenta.Pagada &&
                           v.Activo)
                .ToListAsync();

            var reporte = new ReporteVentasDTO
            {
                FechaInicio = inicio,
                FechaFin = fin,
                TotalVentas = ventas.Count,
                TotalFacturado = ventas.Sum(v => v.Total),
                TotalDescuentos = ventas.Sum(v => v.DescuentoTotal),
                GananciaNeta = ventas.Sum(v => v.Subtotal) - ventas
                    .SelectMany(v => v.Detalles)
                    .Sum(d => (d.Producto?.PrecioCompra ?? 0) * d.Cantidad),
                VentasPorDia = ventas
                    .GroupBy(v => v.Fecha.Date)
                    .Select(g => new VentaPorDiaDTO
                    {
                        Fecha = g.Key,
                        CantidadVentas = g.Count(),
                        Total = g.Sum(v => v.Total)
                    })
                    .OrderBy(v => v.Fecha)
                    .ToList(),
                ProductosMasVendidos = ventas
                    .SelectMany(v => v.Detalles)
                    .GroupBy(d => d.ProductoId)
                    .Select(g => new ProductoMasVendidoDTO
                    {
                        ProductoId = g.Key,
                        Nombre = g.First().Producto?.Nombre ?? "",
                        CantidadVendida = g.Sum(d => d.Cantidad),
                        TotalGenerado = g.Sum(d => d.Subtotal)
                    })
                    .OrderByDescending(p => p.CantidadVendida)
                    .Take(10)
                    .ToList()
            };

            return Ok(reporte);
        }

        [HttpGet("stock")]
        public async Task<IActionResult> ReporteStock()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Activo && p.Estado != EstadoProducto.Descontinuado)
                .ToListAsync();

            var reporte = new ReporteStockDTO
            {
                TotalProductos = productos.Count,
                ProductosConStock = productos.Count(p => p.Stock > 0),
                ProductosSinStock = productos.Count(p => p.Stock == 0),
                CantidadProductosBajoStock = productos.Count(p => p.Stock <= p.StockMinimo && p.Stock > 0),
                ValorInventario = productos.Sum(p => p.Stock * p.PrecioCompra),
                ProductosBajoStock = productos
                    .Where(p => p.Stock <= p.StockMinimo)
                    .Select(p => new ProductoBajoStockDTO
                    {
                        Id = p.Id,
                        CodigoBarras = p.CodigoBarras,
                        Nombre = p.Nombre,
                        Stock = p.Stock,
                        StockMinimo = p.StockMinimo,
                        CategoriaNombre = p.Categoria?.Nombre ?? ""
                    })
                    .OrderBy(p => p.Stock)
                    .ToList()
            };

            return Ok(reporte);
        }
    }
}