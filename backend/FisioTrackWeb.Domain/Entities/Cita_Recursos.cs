using System.ComponentModel.DataAnnotations.Schema;

namespace FisioTrackWeb.Domain.Entities
{
    public class Cita_Recursos
    {
        public int Id { get; set; }

        public int CitaId { get; set; }
        [ForeignKey("CitaId")]
        public Cita? Cita { get; set; }

        public int RecursoTerapiaId { get; set; }
        [ForeignKey("RecursoTerapiaId")]
        public RecursoTerapia? RecursoTerapia { get; set; }

        public int CantidadPlanificada { get; set; }
        
        public bool Usado { get; set; }
    }
}
