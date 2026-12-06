using System;

namespace VentasSiul.Models.Entities
{
    public class Configuracion : EntidadBase
    {
        public int Id { get; set; }
        public string Clave { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime FechaActualizacion { get; set; } = DateTime.Now;
    }
}
