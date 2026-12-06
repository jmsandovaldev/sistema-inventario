namespace VentasSiul.Models.DTOs
{
    public class ConfiguracionDTO
    {
        public int Id { get; set; }
        public string Clave { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime FechaActualizacion { get; set; }
    }

    public class ConfiguracionUpdateDTO
    {
        public string Valor { get; set; } = string.Empty;
    }

    public class ParametrosClienteFrecuenteDTO
    {
        public int MinComprasFrecuente { get; set; }
        public int PeriodoComprasMeses { get; set; }
        public decimal MinMontoFrecuente { get; set; }
        public int PeriodoMontoMeses { get; set; }
    }
}
