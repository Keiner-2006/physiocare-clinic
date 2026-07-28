namespace FisioTrackWeb.Domain.Entities
{
    public class TerapiaEspecialidad
    {
        public int Id { get; set; }
        public int TipoTerapiaId { get; set; }
        public int EspecialidadId { get; set; }

        public TiposTerapia? TipoTerapia { get; set; }
        public Especialidad? Especialidad { get; set; }
    }
}
