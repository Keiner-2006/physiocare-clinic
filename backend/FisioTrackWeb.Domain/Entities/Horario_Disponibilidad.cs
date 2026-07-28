using System;

namespace FisioTrackWeb.Domain.Entities
{
    public class Horario_Disponibilidad
    {
        public int Id { get; set; }

        public int TerapeutaId { get; set; }
        
        [System.ComponentModel.DataAnnotations.Schema.ForeignKey("TerapeutaId")]
        public Fisioterapeuta? Fisioterapeuta { get; set; }

        public DayOfWeek DiaSemana { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public bool Disponible { get; set; }
    }
}
