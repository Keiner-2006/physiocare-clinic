using AutoMapper;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Pacientes
{
    public class GetAllPacientesUseCase : IGetAllPacientesUseCase
    {
        private readonly IPacienteRepository _pacienteRepository;
        private readonly IMapper _mapper;

        public GetAllPacientesUseCase(IPacienteRepository pacienteRepository, IMapper mapper)
        {
            _pacienteRepository = pacienteRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PacienteDto>> ExecuteAsync()
        {
            var pacientes = await _pacienteRepository.GetAllWithDetailsAsync();
            return _mapper.Map<IEnumerable<PacienteDto>>(pacientes);
        }
    }
}
