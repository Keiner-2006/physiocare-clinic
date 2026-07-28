using AutoMapper;
using FisioTrackWeb.Application.DTOs.Alergias;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Alergias
{
    public class GetAllAlergiasUseCase : IGetAllAlergiasUseCase
    {
        private readonly IAlergiaRepository _repository;
        private readonly IMapper _mapper;

        public GetAllAlergiasUseCase(IAlergiaRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AlergiaDto>> ExecuteAsync()
        {
            var alergias = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<AlergiaDto>>(alergias);
        }
    }
}
