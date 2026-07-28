using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Pacientes
{
    public class MarcarPacienteDiagnosticadoUseCase : IMarcarPacienteDiagnosticadoUseCase
    {
        private readonly IPacienteRepository _pacienteRepository;

        public MarcarPacienteDiagnosticadoUseCase(IPacienteRepository pacienteRepository)
        {
            _pacienteRepository = pacienteRepository;
        }

        public async Task ExecuteAsync(int pacienteId)
        {
            var paciente = await _pacienteRepository.GetByIdAsync(pacienteId);
            if (paciente == null)
                throw new KeyNotFoundException("Paciente no encontrado");

            paciente.Diagnosticado = true;
            await _pacienteRepository.UpdateAsync(paciente);
        }
    }
}
