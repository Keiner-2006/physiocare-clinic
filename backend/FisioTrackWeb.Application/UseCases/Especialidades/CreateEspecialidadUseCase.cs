using AutoMapper;
using FisioTrackWeb.Application.DTOs.Especialidades;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Especialidades
{
    public class CreateEspecialidadUseCase : ICreateEspecialidadUseCase
    {
        private readonly IEspecialidadRepository _especialidadRepository;
        private readonly IMapper _mapper;

        public CreateEspecialidadUseCase(IEspecialidadRepository especialidadRepository, IMapper mapper)
        {
            _especialidadRepository = especialidadRepository;
            _mapper = mapper;
        }

        public async Task<EspecialidadDto> ExecuteAsync(CreateEspecialidadDto dto)
        {
            var especialidad = _mapper.Map<Especialidad>(dto);
            var created = await _especialidadRepository.AddAsync(especialidad);
            return _mapper.Map<EspecialidadDto>(created);
        }
    }
}
