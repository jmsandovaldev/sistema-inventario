using System;
using System.Collections.Generic;

namespace VentasSiul.Models.Entities
{
    public class Cliente : EntidadBase
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public decimal LimiteCredito { get; set; } = 0;
        public string? Notas { get; set; }

        public List<Venta> Ventas { get; set; } = new();
    }
}