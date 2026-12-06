namespace VentasSiul.Models.DTOs
{
    public class ProductoComponenteDTO
    {
        public int Id { get; set; }
        public int ProductoPadreId { get; set; }
        public int ComponenteId { get; set; }
        public string? ComponenteNombre { get; set; }
        public string? ComponenteCodigo { get; set; }
        public decimal Cantidad { get; set; }
    }

    public class ProductoComponenteCreateDTO
    {
        public int ComponenteId { get; set; }
        public decimal Cantidad { get; set; }
    }
}
