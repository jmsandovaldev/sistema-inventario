namespace VentasSiul.Models.DTOs
{
    public class ProveedorDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? RazonSocial { get; set; }
        public string? Rfc { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public string? Direccion { get; set; }
        public string? Contacto { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int CantidadCompras { get; set; }
    }

    public class ProveedorCreateDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string? RazonSocial { get; set; }
        public string? Rfc { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public string? Direccion { get; set; }
        public string? Contacto { get; set; }
    }

    public class ProveedorUpdateDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string? RazonSocial { get; set; }
        public string? Rfc { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public string? Direccion { get; set; }
        public string? Contacto { get; set; }
    }
}
