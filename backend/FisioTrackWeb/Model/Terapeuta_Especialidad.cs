using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FisioTrackWeb.Model
{
    public class Terapeuta_Especialidad
    {
        public int Id { get; set; }

        public int TerapeutaId { get; set; }
        [ForeignKey("TerapeutaId")]
        public Terapeuta? Terapeuta { get; set; }

        public int EspecialidadId { get; set; }
        [ForeignKey("EspecialidadId")]
        public Especialidad? Especialidad { get; set; }
    }
}
