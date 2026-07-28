using System.ComponentModel.DataAnnotations.Schema;

namespace FisioTrackWeb.Model
{
    public class Historial_Estatico_Paciente
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        [ForeignKey("PacienteId")]
        public Paciente? Paciente { get; set; }

        public string? HistoriaBase { get; set; }
        public string DiagnosticoActual { get; set; }

        // Relación con Historial_Alergias (uno a muchos)
        
    }
}
