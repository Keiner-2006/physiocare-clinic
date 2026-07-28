namespace FisioTrackWeb.Domain.Entities
{
    public class Sesion_Recursos
    {
        public int Id { get; set; }

        public int SesionId { get; set; }
        public Sesion? Sesion { get; set; }

        public int RecursoTerapiaId { get; set; }
        public RecursoTerapia? RecursoTerapia { get; set; }

        public int CantidadUtilizada { get; set; }
    }
}
