using System;

namespace FisioTrackWeb.Application.DTOs.Fisioterapeutas
{
    public class HorarioDisponibilidadDto
    {
        public int Id { get; set; }
        public int FisioterapeutaId { get; set; }
        public string? NombreFisioterapeuta { get; set; }
        public DayOfWeek DiaSemana { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public bool Disponible { get; set; }
    }
}
