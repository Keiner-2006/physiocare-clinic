using AutoMapper;
using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Domain.Ports;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.Citas
{
    public class UpdateCitaStatusUseCase : IUpdateCitaStatusUseCase
    {
        private readonly ICitaRepository _citaRepository;
        private readonly IMapper _mapper;

        public UpdateCitaStatusUseCase(ICitaRepository citaRepository, IMapper mapper)
        {
            _citaRepository = citaRepository;
            _mapper = mapper;
        }

        public async Task<CitaDto> ExecuteAsync(int id, UpdateCitaStatusDto dto)
        {
            var cita = await _citaRepository.GetByIdAsync(id);
            if (cita == null) return null;

            cita.EstadoCitaId = dto.EstadoCitaId;
            cita.MotivoCancelacion = dto.MotivoCancelacion;

            await _citaRepository.UpdateAsync(cita);
            return _mapper.Map<CitaDto>(cita);
        }
    }
}
