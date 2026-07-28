using System;
using FisioTrackWeb.Domain.Common;

namespace FisioTrackWeb.Domain.Entities
{
    public class TransaccionPago : AuditableEntity
    {
        public int Id { get; set; }
        public int PlanTratamientoId { get; set; }
        public PlanTratamiento? PlanTratamiento { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPago { get; set; }
        public MetodoPago MetodoPago { get; set; }
        public string? Nota { get; set; }
    }
}
