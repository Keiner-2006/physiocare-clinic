using AutoMapper;
using FisioTrackWeb.Application.DTOs.Especialidades;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Especialidades
{
    public class GetAllEspecialidadesUseCase : IGetAllEspecialidadesUseCase
    {
        private readonly IEspecialidadRepository _especialidadRepository;
        private readonly IMapper _mapper;

        public GetAllEspecialidadesUseCase(IEspecialidadRepository especialidadRepository, IMapper mapper)
        {
            _especialidadRepository = especialidadRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EspecialidadDto>> ExecuteAsync()
        {
            var especialidades = await _especialidadRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<EspecialidadDto>>(especialidades);
        }
    }
}
