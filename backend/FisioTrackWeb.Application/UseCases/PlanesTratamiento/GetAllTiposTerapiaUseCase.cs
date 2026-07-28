using AutoMapper;
using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using FisioTrackWeb.Domain.Ports;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.PlanesTratamiento
{
    public class GetAllTiposTerapiaUseCase : IGetAllTiposTerapiaUseCase
    {
        private readonly ITiposTerapiaRepository _repository;
        private readonly IMapper _mapper;

        public GetAllTiposTerapiaUseCase(ITiposTerapiaRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TipoTerapiaDto>> ExecuteAsync()
        {
            var tipos = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<TipoTerapiaDto>>(tipos);
        }
    }
}
