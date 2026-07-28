using System;

namespace FisioTrackWeb.Application.DTOs.Fisioterapeutas
{
    public class CreateHorarioDto
    {
        public int FisioterapeutaId { get; set; }
        public DayOfWeek DiaSemana { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public bool Disponible { get; set; }
    }
}
