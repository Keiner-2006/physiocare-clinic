using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace FisioTrackWeb.Model
{
    public class Sesion
    {
        public int Id { get; set; }

        public int CitaId { get; set; }
        [ForeignKey("CitaId")]
        public Cita? Cita { get; set; }
        public int PlanTratamientoId { get; set; }
        [ForeignKey("PlanTratamientoId")]
        public PlanTratamiento? PlanTratamiento { get; set; }

        public int TerapeutaId { get; set; }
        [ForeignKey("TerapeutaId")]
        public Terapeuta? Terapeuta { get; set; }

        public string? NotasSesion { get; set; }
        public string? ProgresoRealizado { get; set; }
        public string? Recomendaciones { get; set; }
        public bool Realizada { get; set; }

        public ICollection<Sesion_Recursos>? RecursosUtilizados { get; set; }
    }
}
