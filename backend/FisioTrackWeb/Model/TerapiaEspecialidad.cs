using System.Text.Json.Serialization;

namespace FisioTrackWeb.Model
{
    public class TerapiaEspecialidad
    {
        public int Id { get; set; }
        public int TipoTerapiaId { get; set; }
        public int EspecialidadId { get; set; }

        [JsonIgnore]
        public TiposTerapia? TipoTerapia { get; set; }
        [JsonIgnore]
        public Especialidad? Especialidad { get; set; }
    }
}
