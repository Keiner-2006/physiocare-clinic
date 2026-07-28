namespace FisioTrackWeb.Domain.Common
{
    public enum EstadoPago
    {
        Pendiente = 0,
        Parcial = 1,
        Pagado = 2
    }

    public enum MetodoPago
    {
        Efectivo = 0,
        Transferencia = 1,
        Tarjeta = 2
    }
}
