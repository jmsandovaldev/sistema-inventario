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
    public class VentasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;

        public VentasController(ApplicationDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ventas = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles).ThenInclude(d => d.Producto)
                .Include(v => v.Pagos)
                .Where(v => v.Activo)
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();

            return Ok(ventas.Select(MapearVentaDTO));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles).ThenInclude(d => d.Producto)
                .Include(v => v.Pagos)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
                return NotFound(new { message = "Venta no encontrada" });

            return Ok(MapearVentaDTO(venta));
        }

        [HttpPost]
        [Authorize(Roles = "Administrador,Vendedor")]
        public async Task<IActionResult> Create([FromBody] VentaCreateDTO dto)
        {
            if (dto.Detalles == null || dto.Detalles.Count == 0)
                return BadRequest(new { message = "La venta debe tener al menos un producto" });

            var productoIds = dto.Detalles.Select(d => d.ProductoId).ToList();
            var productos = await _context.Productos
                .Where(p => productoIds.Contains(p.Id) && p.Activo)
                .ToListAsync();

            if (productos.Count != productoIds.Count)
                return BadRequest(new { message = "Uno o mas productos no existen" });

            if (!Enum.TryParse<FormaPago>(dto.FormaPago, true, out var formaPago))
                formaPago = FormaPago.Efectivo;

            if (!Enum.TryParse<EstadoVenta>(dto.Estado, true, out var estadoInicial))
                estadoInicial = EstadoVenta.Pagada;

            // Generar folio
            var año = DateTime.Now.Year;
            var mes = DateTime.Now.Month;
            var consecutivo = await _context.Consecutivos
                .FirstOrDefaultAsync(c => c.TipoDocumento == "Venta" && c.Año == año && c.Mes == mes);

            int ultimo = 0;
            if (consecutivo == null)
            {
                consecutivo = new Consecutivo
                {
                    TipoDocumento = "Venta",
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

            var folio = $"V-{año.ToString().Substring(2)}{mes:D2}-{ultimo:D6}";

            // Crear venta
            var venta = new Venta
            {
                Folio = folio,
                Fecha = DateTime.Now,
                ClienteId = dto.ClienteId,
                ClienteNombre = dto.ClienteNombre,
                FormaPagoVenta = formaPago,
                Estado = estadoInicial,
                Notas = dto.Notas,
                FechaVencimiento = dto.FechaVencimiento,
                Activo = true,
                FechaCreacion = DateTime.Now
            };

            decimal subtotal = 0;
            decimal descuentoTotal = 0;

            foreach (var detalleDto in dto.Detalles)
            {
                var producto = productos.First(p => p.Id == detalleDto.ProductoId);

                if (producto.Stock < detalleDto.Cantidad)
                    return BadRequest(new { message = $"Stock insuficiente para {producto.Nombre}" });

                // Determinar precio (mayoreo o unitario)
                decimal precioUnitario = producto.PrecioVenta;
                bool aplicoMayoreo = false;

                if (producto.PrecioMayoreo.HasValue &&
                    producto.CantidadMinMayoreo.HasValue &&
                    detalleDto.Cantidad >= producto.CantidadMinMayoreo.Value)
                {
                    precioUnitario = producto.PrecioMayoreo.Value;
                    aplicoMayoreo = true;
                }

                // Calcular descuento
                decimal descuento = 0;
                TipoDescuento? tipoDescuento = null;

                if (detalleDto.Descuento.HasValue && detalleDto.Descuento.Value > 0)
                {
                    tipoDescuento = detalleDto.TipoDescuento?.ToLower() == "porcentaje"
                        ? TipoDescuento.Porcentaje
                        : TipoDescuento.Monto;

                    if (tipoDescuento == TipoDescuento.Porcentaje)
                        descuento = (precioUnitario * detalleDto.Cantidad) * (detalleDto.Descuento.Value / 100);
                    else
                        descuento = detalleDto.Descuento.Value;
                }

                var subtotalDetalle = (precioUnitario * detalleDto.Cantidad) - descuento;

                venta.Detalles.Add(new DetalleVenta
                {
                    ProductoId = producto.Id,
                    Cantidad = detalleDto.Cantidad,
                    PrecioOriginal = producto.PrecioVenta,
                    PrecioUnitario = precioUnitario,
                    Descuento = descuento,
                    TipoDescuento = tipoDescuento,
                    AplicoMayoreo = aplicoMayoreo,
                    Subtotal = subtotalDetalle,
                    Activo = true
                });

                subtotal += subtotalDetalle;
                descuentoTotal += descuento;

                // Descontar stock (usando entero)
                producto.Stock -= (int)detalleDto.Cantidad;
                producto.FechaActualizacion = DateTime.Now;
            }

            venta.Subtotal = subtotal;
            venta.DescuentoTotal = descuentoTotal;
            venta.Total = subtotal;
            venta.MontoPagado = dto.MontoPagado;
            venta.SaldoPendiente = venta.Total - dto.MontoPagado;

            // Registrar pago inicial si hay
            if (dto.MontoPagado > 0)
            {
                venta.Pagos.Add(new PagoVenta
                {
                    Monto = dto.MontoPagado,
                    FormaPago = formaPago,
                    Fecha = DateTime.Now,
                    Activo = true
                });
            }

            // Ajustar estado según pago
            if (venta.SaldoPendiente <= 0)
            {
                venta.Estado = EstadoVenta.Pagada;
                venta.FechaPagoCompleto = DateTime.Now;
            }
            else if (venta.MontoPagado > 0)
            {
                venta.Estado = EstadoVenta.Credito;
            }
            else
            {
                venta.Estado = EstadoVenta.Pendiente;
            }

            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "Crear", "Venta", venta.Id,
                datosNuevos: System.Text.Json.JsonSerializer.Serialize(new
                {
                    venta.Id,
                    venta.Folio,
                    venta.Total,
                    Estado = venta.Estado.ToString()
                }));

            return CreatedAtAction(nameof(GetById), new { id = venta.Id }, new { id = venta.Id, folio = venta.Folio, total = venta.Total });
        }

        [HttpPost("{id}/pagos")]
        [Authorize(Roles = "Administrador,Vendedor")]
        public async Task<IActionResult> RegistrarPago(int id, [FromBody] RegistrarPagoDTO dto)
        {
            var venta = await _context.Ventas
                .Include(v => v.Pagos)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
                return NotFound(new { message = "Venta no encontrada" });

            if (venta.Estado == EstadoVenta.Cancelada || venta.Estado == EstadoVenta.Devuelta)
                return BadRequest(new { message = "No se puede pagar una venta cancelada o devuelta" });

            if (dto.Monto <= 0)
                return BadRequest(new { message = "El monto debe ser mayor a 0" });

            if (dto.Monto > venta.SaldoPendiente)
                return BadRequest(new { message = $"El monto excede el saldo pendiente ({venta.SaldoPendiente:C2})" });

            if (!Enum.TryParse<FormaPago>(dto.FormaPago, true, out var formaPago))
                formaPago = FormaPago.Efectivo;

            var pago = new PagoVenta
            {
                VentaId = venta.Id,
                Monto = dto.Monto,
                FormaPago = formaPago,
                Referencia = dto.Referencia,
                Notas = dto.Notas,
                Fecha = DateTime.Now,
                Activo = true
            };

            _context.PagosVenta.Add(pago);

            venta.MontoPagado += dto.Monto;
            venta.SaldoPendiente -= dto.Monto;
            venta.FechaActualizacion = DateTime.Now;

            if (venta.SaldoPendiente <= 0)
            {
                venta.Estado = EstadoVenta.Pagada;
                venta.SaldoPendiente = 0;
                venta.FechaPagoCompleto = DateTime.Now;
            }
            else
            {
                venta.Estado = EstadoVenta.Credito;
            }

            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                "RegistrarPago", "Venta", venta.Id,
                datosNuevos: System.Text.Json.JsonSerializer.Serialize(new
                {
                    PagoId = pago.Id,
                    pago.Monto,
                    venta.SaldoPendiente,
                    Estado = venta.Estado.ToString()
                }));

            return Ok(new
            {
                message = "Pago registrado",
                montoPagado = venta.MontoPagado,
                saldoPendiente = venta.SaldoPendiente,
                estado = venta.Estado.ToString()
            });
        }

        [HttpPost("{id}/entregar")]
        [Authorize(Roles = "Administrador,Vendedor")]
        public async Task<IActionResult> MarcarEntregada(int id)
        {
            var venta = await _context.Ventas.FindAsync(id);
            if (venta == null)
                return NotFound(new { message = "Venta no encontrada" });

            if (venta.Estado == EstadoVenta.Cancelada || venta.Estado == EstadoVenta.Devuelta)
                return BadRequest(new { message = "No se puede entregar una venta cancelada o devuelta" });

            venta.FechaEntrega = DateTime.Now;
            venta.FechaActualizacion = DateTime.Now;

            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync("MarcarEntregada", "Venta", venta.Id);

            return Ok(new { message = "Venta marcada como entregada" });
        }

        [HttpGet("con-saldo")]
        [Authorize(Roles = "Administrador,Vendedor")]
        public async Task<IActionResult> GetConSaldo()
        {
            var ventas = await _context.Ventas
                .Include(v => v.Cliente)
                .Where(v => v.SaldoPendiente > 0 &&
                           v.Estado != EstadoVenta.Cancelada &&
                           v.Estado != EstadoVenta.Devuelta &&
                           v.Activo)
                .OrderBy(v => v.FechaVencimiento)
                .Select(v => new
                {
                    v.Id,
                    v.Folio,
                    v.Fecha,
                    ClienteNombre = v.Cliente != null ? v.Cliente.NombreCompleto : v.ClienteNombre ?? "General",
                    v.Total,
                    v.MontoPagado,
                    v.SaldoPendiente,
                    v.FechaVencimiento,
                    Estado = v.Estado.ToString(),
                    DiasVencidos = v.FechaVencimiento.HasValue
                        ? (DateTime.Now - v.FechaVencimiento.Value).Days
                        : 0
                })
                .ToListAsync();

            return Ok(ventas);
        }

        [HttpGet("pendientes-entrega")]
        [Authorize(Roles = "Administrador,Vendedor")]
        public async Task<IActionResult> GetPendientesEntrega()
        {
            var ventas = await _context.Ventas
                .Include(v => v.Cliente)
                .Where(v => v.FechaEntrega == null &&
                           v.Estado != EstadoVenta.Cancelada &&
                           v.Estado != EstadoVenta.Devuelta &&
                           v.Activo)
                .OrderBy(v => v.Fecha)
                .Select(v => new
                {
                    v.Id,
                    v.Folio,
                    v.Fecha,
                    ClienteNombre = v.Cliente != null ? v.Cliente.NombreCompleto : v.ClienteNombre ?? "General",
                    v.Total,
                    Estado = v.Estado.ToString(),
                    DiasEsperando = (DateTime.Now - v.Fecha).Days
                })
                .ToListAsync();

            return Ok(ventas);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Cancelar(int id, [FromBody] CancelarVentaDTO dto)
        {
            var venta = await _context.Ventas
                .Include(v => v.Detalles)
                .Include(v => v.Pagos)
                .Include(v => v.Facturas)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
                return NotFound(new { message = "Venta no encontrada" });

            if (venta.Estado == EstadoVenta.Cancelada || venta.Estado == EstadoVenta.Devuelta)
                return BadRequest(new { message = "La venta ya esta cancelada o devuelta" });

            // Si está facturada, primero cancelar factura
            if (venta.EstaFacturada)
                return BadRequest(new { message = "La venta esta facturada. Cancele la factura primero." });

            var tipoCancelacion = dto.TipoCancelacion?.ToLower() == "devuelta"
                ? EstadoVenta.Devuelta
                : EstadoVenta.Cancelada;

            if (tipoCancelacion == EstadoVenta.Devuelta && venta.FechaEntrega == null)
                return BadRequest(new { message = "No se puede devolver una venta no entregada" });

            // Devolver stock
            if (dto.DevolverStock)
            {
                foreach (var detalle in venta.Detalles)
                {
                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                    if (producto != null)
                    {
                        producto.Stock += (int)detalle.Cantidad;
                        producto.FechaActualizacion = DateTime.Now;
                    }
                }
            }

            venta.Estado = tipoCancelacion;
            venta.MotivoCancelacion = dto.Motivo;
            venta.FechaActualizacion = DateTime.Now;

            // Reembolso
            if (dto.ReembolsarDinero && venta.MontoPagado > 0)
            {
                var reembolso = new PagoVenta
                {
                    VentaId = venta.Id,
                    Monto = -venta.MontoPagado,
                    FormaPago = venta.FormaPagoVenta,
                    Notas = $"Reembolso por {tipoCancelacion}: {dto.Motivo}",
                    Fecha = DateTime.Now,
                    Activo = true
                };

                _context.PagosVenta.Add(reembolso);
                venta.SaldoPendiente = 0;
            }

            await _context.SaveChangesAsync();

            await _auditService.RegistrarAsync(
                tipoCancelacion.ToString(), "Venta", venta.Id,
                datosNuevos: System.Text.Json.JsonSerializer.Serialize(new
                {
                    venta.Id,
                    Motivo = dto.Motivo,
                    TipoCancelacion = tipoCancelacion.ToString()
                }));

            return Ok(new
            {
                message = $"Venta marcada como {tipoCancelacion}",
                estado = tipoCancelacion.ToString(),
                stockDevuelto = dto.DevolverStock,
                reembolso = dto.ReembolsarDinero ? venta.MontoPagado : 0
            });
        }

        private static VentaDTO MapearVentaDTO(Venta v)
        {
            return new VentaDTO
            {
                Id = v.Id,
                Folio = v.Folio,
                Fecha = v.Fecha,
                ClienteId = v.ClienteId,
                ClienteNombre = v.Cliente != null ? v.Cliente.NombreCompleto : v.ClienteNombre ?? "General",
                Subtotal = v.Subtotal,
                DescuentoTotal = v.DescuentoTotal,
                Total = v.Total,
                MontoPagado = v.MontoPagado,
                SaldoPendiente = v.SaldoPendiente,
                Estado = v.Estado.ToString(),
                FormaPago = v.FormaPagoVenta.ToString(),
                FechaPagoCompleto = v.FechaPagoCompleto,
                FechaVencimiento = v.FechaVencimiento,
                FechaEntrega = v.FechaEntrega,
                EstaFacturada = v.EstaFacturada,
                Notas = v.Notas,
                MotivoCancelacion = v.MotivoCancelacion,
                Detalles = v.Detalles.Select(d => new DetalleVentaDTO
                {
                    ProductoId = d.ProductoId,
                    ProductoNombre = d.Producto?.Nombre ?? "",
                    ProductoCodigo = d.Producto?.CodigoBarras ?? "",
                    Cantidad = d.Cantidad,
                    PrecioOriginal = d.PrecioOriginal,
                    PrecioUnitario = d.PrecioUnitario,
                    Descuento = d.Descuento,
                    TipoDescuento = d.TipoDescuento?.ToString(),
                    AplicoMayoreo = d.AplicoMayoreo,
                    Subtotal = d.Subtotal
                }).ToList(),
                Pagos = v.Pagos.Select(p => new PagoVentaDTO
                {
                    Id = p.Id,
                    Monto = p.Monto,
                    FormaPago = p.FormaPago.ToString(),
                    Referencia = p.Referencia,
                    Notas = p.Notas,
                    Fecha = p.Fecha
                }).ToList()
            };
        }
    }
}