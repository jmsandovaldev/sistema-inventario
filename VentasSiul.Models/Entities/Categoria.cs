using System;
using System.Collections.Generic;

namespace VentasSiul.Models.Entities
{
    public class Categoria : EntidadBase
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaActualizacion { get; set; }
        
        public List<Producto> Productos { get; set; } = new();
    }
}
