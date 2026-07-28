using AutoMapper;
using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Domain.Ports;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.Citas
{
    public class GetCitaByIdUseCase : IGetCitaByIdUseCase
    {
        private readonly ICitaRepository _citaRepository;
        private readonly IMapper _mapper;

        public GetCitaByIdUseCase(ICitaRepository citaRepository, IMapper mapper)
        {
            _citaRepository = citaRepository;
            _mapper = mapper;
        }

        public async Task<CitaDto?> ExecuteAsync(int id)
        {
            var cita = await _citaRepository.GetByIdAsync(id);
            if (cita == null) return null;
            return _mapper.Map<CitaDto>(cita);
        }
    }
}
