namespace VentasSiul.Models.DTOs
{
    public class ReporteVentasDTO
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int TotalVentas { get; set; }
        public decimal TotalFacturado { get; set; }
        public decimal TotalDescuentos { get; set; }
        public decimal GananciaNeta { get; set; }
        public List<VentaPorDiaDTO> VentasPorDia { get; set; } = new();
        public List<ProductoMasVendidoDTO> ProductosMasVendidos { get; set; } = new();
    }

    public class VentaPorDiaDTO
    {
        public DateTime Fecha { get; set; }
        public int CantidadVentas { get; set; }
        public decimal Total { get; set; }
    }

    public class ProductoMasVendidoDTO
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal CantidadVendida { get; set; }
        public decimal TotalGenerado { get; set; }
    }

    public class ReporteStockDTO
    {
        public int TotalProductos { get; set; }
        public int ProductosConStock { get; set; }
        public int ProductosSinStock { get; set; }
        public int CantidadProductosBajoStock { get; set; }
        public decimal ValorInventario { get; set; }
        public List<ProductoBajoStockDTO> ProductosBajoStock { get; set; } = new();
    }

 
















   public class ProductoBajoStockDTO
    {
        public int Id { get; set; }
        public string CodigoBarras { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int Stock { get; set; }
        public int StockMinimo { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
    }
}
