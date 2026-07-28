using System;

namespace FisioTrackWeb.Application.DTOs.Pagos
{
    public class TransaccionPagoDto
    {
        public int Id { get; set; }
        public int PlanTratamientoId { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPago { get; set; }
        public string MetodoPago { get; set; }
        public string? Nota { get; set; }
    }

    public class CreateTransaccionPagoDto
    {
        public int PlanTratamientoId { get; set; }
        public decimal Monto { get; set; }
        public int MetodoPago { get; set; } // Enum index
        public string? Nota { get; set; }
    }
}
