using VentasSiul.Models.Entities;

namespace VentasSiul.API.Services
{
    public interface IAuditService
    {
        Task RegistrarAsync(string accion, string entidad, int? entidadId,
            string? datosAnteriores = null, string? datosNuevos = null,
            bool exitoso = true, string? mensajeError = null);

        Task RegistrarLoginAsync(string usuario, int? usuarioId, bool exitoso,
            string? razonFallo = null, string? tokenJWT = null);
    }
}