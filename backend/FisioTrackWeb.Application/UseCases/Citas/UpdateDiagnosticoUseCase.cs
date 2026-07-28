using AutoMapper;
using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Domain.Ports;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.Citas
{
    public class UpdateDiagnosticoUseCase : IUpdateDiagnosticoUseCase
    {
        private readonly ICitaRepository _citaRepository;
        private readonly IPacienteRepository _pacienteRepository;
        private readonly IMapper _mapper;

        public UpdateDiagnosticoUseCase(
            ICitaRepository citaRepository,
            IPacienteRepository pacienteRepository,
            IMapper mapper)
        {
            _citaRepository = citaRepository;
            _pacienteRepository = pacienteRepository;
            _mapper = mapper;
        }

        public async Task<CitaDto?> ExecuteAsync(int citaId, UpdateDiagnosticoDto dto)
        {
            var cita = await _citaRepository.GetByIdAsync(citaId);
            if (cita == null) return null;

            // Actualizar el diagnóstico de la cita
            cita.EstadoDiagnostico = dto.EstadoDiagnostico;
            cita.FechaHoraDiagnostico = dto.FechaHoraDiagnostico;

            await _citaRepository.UpdateAsync(cita);

            // Si el diagnóstico está marcado como "Diagnosticado", actualizar el paciente
            if (dto.EstadoDiagnostico == "Diagnosticado" && cita.PacienteId > 0)
            {
                var paciente = await _pacienteRepository.GetByIdAsync(cita.PacienteId);
                if (paciente != null)
                {
                    paciente.Diagnosticado = true;
                    await _pacienteRepository.UpdateAsync(paciente);
                }
            }

            return _mapper.Map<CitaDto>(cita);
        }
    }
}
