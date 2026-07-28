using AutoMapper;
using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Domain.Ports;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.Fisioterapeutas
{
    public class GetFisioterapeutaByIdUseCase : IGetFisioterapeutaByIdUseCase
    {
        private readonly IFisioterapeutaRepository _repository;
        private readonly IMapper _mapper;

        public GetFisioterapeutaByIdUseCase(IFisioterapeutaRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<FisioterapeutaDto> ExecuteAsync(int id)
        {
            var f = await _repository.GetByIdWithDetailsAsync(id);
            return _mapper.Map<FisioterapeutaDto>(f);
        }
    }
}
