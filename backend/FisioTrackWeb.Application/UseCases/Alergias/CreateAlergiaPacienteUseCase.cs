using FisioTrackWeb.Application.DTOs.Alergias;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Alergias
{
    public class CreateAlergiaPacienteUseCase : ICreateAlergiaPacienteUseCase
    {
        private readonly IHistorialAlergiasRepository _historialAlergiasRepository;
        private readonly IHistorialEstaticoPacienteRepository _historialEstaticoRepository;
        private readonly IAlergiaRepository _alergiaRepository;

        public CreateAlergiaPacienteUseCase(
            IHistorialAlergiasRepository historialAlergiasRepository,
            IHistorialEstaticoPacienteRepository historialEstaticoRepository,
            IAlergiaRepository alergiaRepository)
        {
            _historialAlergiasRepository = historialAlergiasRepository;
            _historialEstaticoRepository = historialEstaticoRepository;
            _alergiaRepository = alergiaRepository;
        }

        public async Task<AlergiaDto> ExecuteAsync(CreateAlergiaPacienteDto dto)
        {
            try
            {
                // Buscar o crear el historial estático del paciente
                var historialEstatico = await _historialEstaticoRepository.GetByPacienteIdAsync(dto.PacienteId);
                
                if (historialEstatico == null)
                {
                    // Crear el historial estático si no existe
                    historialEstatico = new Historial_Estatico_Paciente
                    {
                        PacienteId = dto.PacienteId,
                        DiagnosticoActual = string.Empty
                    };
                    
                    await _historialEstaticoRepository.AddAsync(historialEstatico);
                    await _historialEstaticoRepository.SaveChangesAsync();
                }

                // Verificar que la alergia existe
                var alergia = await _alergiaRepository.GetByIdAsync(dto.AlergiaId);
                if (alergia == null)
                {
                    throw new Exception($"La alergia con ID {dto.AlergiaId} no existe");
                }

                // Crear el registro de historial de alergias
                var historialAlergia = new Historial_Alergias
                {
                    HistorialEstaticoPacienteId = historialEstatico.Id,
                    AlergiaId = dto.AlergiaId,
                    Observaciones = dto.Observaciones ?? string.Empty
                };

                await _historialAlergiasRepository.AddAsync(historialAlergia);
                await _historialAlergiasRepository.SaveChangesAsync();

                return new AlergiaDto
                {
                    Id = historialAlergia.Id,
                    NombreAlergia = alergia.NombreAlergia,
                    Descripcion = historialAlergia.Observaciones
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear alergia: {ex.Message}", ex);
            }
        }
    }
}
