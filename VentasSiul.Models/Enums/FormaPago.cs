namespace VentasSiul.Models.Enums
{
    public enum FormaPago
    {
        Efectivo = 1,
        TarjetaCredito = 2,
        TarjetaDebito = 3,
        Transferencia = 4,
        Credito = 5,        // Fiado
        PagoMixto = 6       // Parte efectivo, parte tarjeta
    }
}