using AutoMapper;
using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Domain.Ports;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.Fisioterapeutas
{
    public class UpdateHorarioUseCase : IUpdateHorarioUseCase
    {
        private readonly IHorarioDisponibilidadRepository _repository;
        private readonly IMapper _mapper;

        public UpdateHorarioUseCase(IHorarioDisponibilidadRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<HorarioDisponibilidadDto> ExecuteAsync(int id, HorarioDisponibilidadDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return null;

            _mapper.Map(dto, existing);
            existing.Id = id; // Ensure ID remains same

            await _repository.UpdateAsync(existing);
            return _mapper.Map<HorarioDisponibilidadDto>(existing);
        }
    }
}
