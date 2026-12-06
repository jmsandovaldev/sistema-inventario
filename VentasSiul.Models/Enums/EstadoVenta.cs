namespace VentasSiul.Models.Enums
{
    public enum EstadoVenta
    {
        Pendiente = 1,    // Apartado/pedido - no pagado, no entregado
        Pagada = 2,       // Pago completo al momento
        Credito = 3,      // Debe dinero, se registran abonos
        Cancelada = 4,    // Venta anulada antes de entregar
        Devuelta = 5      // Cliente devolvió el producto después de recibirlo
    }
}