using System;
using System.Collections.Generic;
using VentasSiul.Models.Enums;

namespace VentasSiul.Models.Entities
{
    public class Producto : EntidadBase
    {
        public int Id { get; set; }
        public string CodigoBarras { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        public TipoItem Tipo { get; set; } = TipoItem.Producto;

        public string UnidadVenta { get; set; } = "Pieza";
        public string UnidadBase { get; set; } = "Pieza";
        public decimal FactorConversion { get; set; } = 1;

        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal? PrecioMayoreo { get; set; }
        public int? CantidadMinMayoreo { get; set; }

        public int Stock { get; set; }
        public int StockMinimo { get; set; }
        public int StockMaximo { get; set; }

        public string? Pasillo { get; set; }
        public string? Estante { get; set; }
        public string? Nivel { get; set; }

        public EstadoProducto Estado { get; set; } = EstadoProducto.Activo;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaActualizacion { get; set; }
        public string? ImagenUrl { get; set; }
        public List<ProductoComponente> Componentes { get; set; } = new();
    }
}