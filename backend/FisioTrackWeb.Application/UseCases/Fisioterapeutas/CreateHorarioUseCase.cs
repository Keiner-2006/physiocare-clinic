using AutoMapper;
using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.Fisioterapeutas
{
    public class CreateHorarioUseCase : ICreateHorarioUseCase
    {
        private readonly IHorarioDisponibilidadRepository _repository;
        private readonly IMapper _mapper;

        public CreateHorarioUseCase(IHorarioDisponibilidadRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<HorarioDisponibilidadDto> ExecuteAsync(CreateHorarioDto dto)
        {
            var horario = _mapper.Map<Horario_Disponibilidad>(dto);
            var created = await _repository.AddAsync(horario);
            return _mapper.Map<HorarioDisponibilidadDto>(created);
        }
    }
}
