using System.ComponentModel.DataAnnotations.Schema;

namespace FisioTrackWeb.Model
{
    public class Historial_Alergias
    {
        public int Id { get; set; }

        public int HistorialEstaticoPacienteId { get; set; }
        [ForeignKey("HistorialEstaticoPacienteId")]
        public Historial_Estatico_Paciente? Historial_Estatico_Paciente { get; set; }

        public int AlergiaId { get; set; }
        [ForeignKey("AlergiaId")]
        public Alergia? Alergia { get; set; }

        public string Observaciones { get; set; }
    }
}
