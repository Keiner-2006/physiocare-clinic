using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Domain.Ports;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.Fisioterapeutas
{
    public class GetAllHorariosDisponibilidadUseCase : IGetAllHorariosDisponibilidadUseCase
    {
        private readonly IHorarioDisponibilidadRepository _repository;
        private readonly AutoMapper.IMapper _mapper;

        public GetAllHorariosDisponibilidadUseCase(
            IHorarioDisponibilidadRepository repository,
            AutoMapper.IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<HorarioDisponibilidadDto>> ExecuteAsync()
        {
            var horarios = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<HorarioDisponibilidadDto>>(horarios);
        }
    }
}
