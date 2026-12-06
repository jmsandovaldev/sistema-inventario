namespace VentasSiul.Models.DTOs
{
    public class ProductoDTO
    {
        public int Id { get; set; }
        public string CodigoBarras { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int CategoriaId { get; set; }
        public string? CategoriaNombre { get; set; }
        public int Tipo { get; set; }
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
        public int Estado { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string? ImagenUrl { get; set; }
        public List<ProductoComponenteDTO>? Componentes { get; set; }
    }

    public class ProductoCreateDTO
    {
        public string CodigoBarras { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int CategoriaId { get; set; }
        public string? ImagenUrl { get; set; }
        public int Tipo { get; set; } = 1;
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
        public List<ProductoComponenteCreateDTO>? Componentes { get; set; }
    }

    public class ProductoUpdateDTO
    {
        public string CodigoBarras { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int CategoriaId { get; set; }
        public string? ImagenUrl { get; set; }
        public int Tipo { get; set; }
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
        public int Estado { get; set; }
    }
}