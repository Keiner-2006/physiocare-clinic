using AutoMapper;
using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Fisioterapeutas
{
    public class GetHorarioDisponibilidadUseCase : IGetHorarioDisponibilidadUseCase
    {
        private readonly IHorarioDisponibilidadRepository _repository;
        private readonly IMapper _mapper;

        public GetHorarioDisponibilidadUseCase(IHorarioDisponibilidadRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<HorarioDisponibilidadDto>> ExecuteAsync(int fisioterapeutaId)
        {
            var horarios = await _repository.GetByFisioterapeutaIdAsync(fisioterapeutaId);
            return _mapper.Map<IEnumerable<HorarioDisponibilidadDto>>(horarios);
        }
    }
}
