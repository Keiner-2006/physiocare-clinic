using System.ComponentModel.DataAnnotations;

namespace FisioTrackWeb.Application.DTOs.Alergias
{
    public class CreateAlergiaPacienteDto
    {
        [Required(ErrorMessage = "El ID del paciente es requerido")]
        public int PacienteId { get; set; }

        [Required(ErrorMessage = "El ID de la alergia es requerido")]
        public int AlergiaId { get; set; }

        public string? Observaciones { get; set; }
    }
}
