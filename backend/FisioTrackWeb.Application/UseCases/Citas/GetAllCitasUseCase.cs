using AutoMapper;
using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Citas
{
    public class GetAllCitasUseCase : IGetAllCitasUseCase
    {
        private readonly ICitaRepository _citaRepository;
        private readonly IMapper _mapper;

        public GetAllCitasUseCase(ICitaRepository citaRepository, IMapper mapper)
        {
            _citaRepository = citaRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CitaDto>> ExecuteAsync()
        {
            var citas = await _citaRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CitaDto>>(citas);
        }
    }

    public class GetCitasByPacienteUseCase : IGetCitasByPacienteUseCase
    {
        private readonly ICitaRepository _citaRepository;
        private readonly IMapper _mapper;

        public GetCitasByPacienteUseCase(ICitaRepository citaRepository, IMapper mapper)
        {
            _citaRepository = citaRepository;
            _mapper = mapper; 
        }

        public async Task<IEnumerable<CitaDto>> ExecuteAsync(int pacienteId)
        {
            var citas = await _citaRepository.GetByPacienteIdAsync(pacienteId);
            return _mapper.Map<IEnumerable<CitaDto>>(citas);
        }
    }
}
