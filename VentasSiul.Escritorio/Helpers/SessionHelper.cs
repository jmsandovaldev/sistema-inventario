namespace VentasSiul.Escritorio.Helpers;

public static class SessionHelper
{
    public static string Token { get; set; } = string.Empty;
    public static string Usuario { get; set; } = string.Empty;
    public static string NombreCompleto { get; set; } = string.Empty;
    public static string Rol { get; set; } = string.Empty;
    public static DateTime ExpiraEn { get; set; }
}