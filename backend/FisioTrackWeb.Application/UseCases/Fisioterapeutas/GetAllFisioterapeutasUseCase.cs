using AutoMapper;
using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Fisioterapeutas
{
    public class GetAllFisioterapeutasUseCase : IGetAllFisioterapeutasUseCase
    {
        private readonly IFisioterapeutaRepository _fisioterapeutaRepository;
        private readonly IMapper _mapper;

        public GetAllFisioterapeutasUseCase(IFisioterapeutaRepository fisioterapeutaRepository, IMapper mapper)
        {
            _fisioterapeutaRepository = fisioterapeutaRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FisioterapeutaDto>> ExecuteAsync()
        {
            // Cargar fisioterapeutas incluyendo sus especialidades para evitar arrays vacíos
            var fisioterapeutas = await _fisioterapeutaRepository.GetAllWithEspecialidadesAsync();
            return _mapper.Map<IEnumerable<FisioterapeutaDto>>(fisioterapeutas);
        }
    }
}
