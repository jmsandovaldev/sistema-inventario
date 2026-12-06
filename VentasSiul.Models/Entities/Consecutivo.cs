namespace VentasSiul.Models.Entities
{
    public class Consecutivo : EntidadBase
    {
        public int Id { get; set; }
        public string TipoDocumento { get; set; } = string.Empty;
        public int Año { get; set; }
        public int Mes { get; set; }
        public int UltimoConsecutivo { get; set; }
    }
}
