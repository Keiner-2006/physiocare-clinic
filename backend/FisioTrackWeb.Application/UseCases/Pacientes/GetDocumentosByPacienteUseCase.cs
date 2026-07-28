using AutoMapper;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Pacientes
{
    public class GetDocumentosByPacienteUseCase : IGetDocumentosByPacienteUseCase
    {
        private readonly IDocumentosClinicosRepository _repository;
        private readonly IMapper _mapper;

        public GetDocumentosByPacienteUseCase(IDocumentosClinicosRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DocumentoClinicoDto>> ExecuteAsync(int pacienteId)
        {
            var docs = await _repository.GetByPacienteIdAsync(pacienteId);
            return _mapper.Map<IEnumerable<DocumentoClinicoDto>>(docs);
        }
    }
}
