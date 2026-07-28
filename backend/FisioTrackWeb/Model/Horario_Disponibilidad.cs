using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace FisioTrackWeb.Model
{
    public class Horario_Disponibilidad
    {
        public int Id { get; set; }

        public int TerapeutaId { get; set; }
        [ForeignKey("TerapeutaId")]
        public Terapeuta? Terapeuta { get; set; }

        public DayOfWeek DiaSemana { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public bool Disponible { get; set; }
    }
}
