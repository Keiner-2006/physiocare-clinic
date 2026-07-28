using FisioTrackWeb.Application.Ports.IServices;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.Services
{
    public class ValidacionAgendaService : IValidacionAgendaService
    {
        private readonly ISesionRepository _sesionRepository;

        public ValidacionAgendaService(ISesionRepository sesionRepository)
        {
            _sesionRepository = sesionRepository;
        }

        public async Task<ResultadoValidacion> ValidarDisponibilidad(
            int fisioterapeutaId, 
            int salaId, 
            DateTime fechaHora, 
            int duracionMinutos)
        {
            // Duración por defecto de 60 minutos si no se especifica
            if (duracionMinutos <= 0)
            {
                duracionMinutos = 60;
            }

            // Validar disponibilidad del fisioterapeuta
            bool fisioterapeutaDisponible = _sesionRepository.EstaFisioterapeutaDisponible(
                fisioterapeutaId, fechaHora, duracionMinutos);

            if (!fisioterapeutaDisponible)
            {
                return ResultadoValidacion.Error(
                    $"El fisioterapeuta no está disponible en el horario seleccionado. Ya tiene una sesión o cita programada en ese momento.");
            }

            // Validar disponibilidad de la sala
            bool salaDisponible = _sesionRepository.EstaSalaDisponible(
                salaId, fechaHora, duracionMinutos);

            if (!salaDisponible)
            {
                return ResultadoValidacion.Error(
                    $"La sala no está disponible en el horario seleccionado. Por favor seleccione otra sala o verifique su estado.");
            }

            return ResultadoValidacion.Ok();
        }
    }
}
