namespace FisioTrackWeb.Domain.Entities
{
    public class Historial_Estatico_Paciente
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }

        public string? HistoriaBase { get; set; }
        public string DiagnosticoActual { get; set; }
    }
}
