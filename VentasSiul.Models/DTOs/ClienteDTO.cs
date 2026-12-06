namespace VentasSiul.Models.DTOs
{
    public class ClienteDTO
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }
        public decimal LimiteCredito { get; set; }
        public int CantidadVentas { get; set; }
        public decimal TotalComprado { get; set; }
        public DateTime? UltimaCompra { get; set; }
        public bool EsClienteFrecuente { get; set; }
    }

    public class ClienteCreateDTO
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public decimal LimiteCredito { get; set; } = 0;
        public string? Notas { get; set; }
    }

    public class ClienteUpdateDTO
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public decimal LimiteCredito { get; set; }
        public string? Notas { get; set; }
    }

    public class ClienteHistorialDTO
    {
 

















       public int ClienteId { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public decimal TotalComprado { get; set; }
        public int CantidadCompras { get; set; }
        public DateTime? UltimaCompra { get; set; }
        public bool EsClienteFrecuente { get; set; }
        public List<ProductoFavoritoDTO> ProductosFavoritos { get; set; } = new();
        public List<VentaResumenDTO> Historial { get; set; } = new();
    }

    public class ProductoFavoritoDTO
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
 













       public decimal CantidadCompras { get; set; }
        public decimal TotalGastado { get; set; }
    }

    public class VentaResumenDTO
    {
        public int VentaId { get; set; }
        public string Folio { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
 









       public string Estado { get; set; } = string.Empty;
    }
}
