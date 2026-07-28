using AutoMapper;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Domain.Ports;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.Pacientes
{
    public class GetAllTiposDocumentoClinicoUseCase : IGetAllTiposDocumentoClinicoUseCase
    {
        private readonly ITiposDocumentoClinicoRepository _repository;
        private readonly IMapper _mapper;

        public GetAllTiposDocumentoClinicoUseCase(ITiposDocumentoClinicoRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TipoDocumentoClinicoDto>> ExecuteAsync()
        {
            var tipos = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<TipoDocumentoClinicoDto>>(tipos);
        }
    }
}
