namespace FisioTrackWeb.Domain.Entities
{
    public class Fisioterapeuta_Especialidad
    {
        public int Id { get; set; }

        public int FisioterapeutaId { get; set; }
        public Fisioterapeuta? Fisioterapeuta { get; set; }

        public int EspecialidadId { get; set; }
        public Especialidad? Especialidad { get; set; }
    }
}
