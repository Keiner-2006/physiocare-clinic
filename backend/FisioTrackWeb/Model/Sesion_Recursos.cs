using System.ComponentModel.DataAnnotations.Schema;

namespace FisioTrackWeb.Model
{
    public class Sesion_Recursos
    {
        public int Id { get; set; }

        public int SesionId { get; set; }
        [ForeignKey("SesionId")]
        public Sesion? Sesion { get; set; }

        public int RecursoTerapiaId { get; set; }
        [ForeignKey("RecursoTerapiaId")]
        public RecursoTerapia? RecursoTerapia { get; set; }

        public int CantidadUtilizada { get; set; }
    }
}
