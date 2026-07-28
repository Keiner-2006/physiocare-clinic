using AutoMapper;
using FisioTrackWeb.Application.DTOs.Recursos;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Recursos
{
    public class GetAllRecursosUseCase : IGetAllRecursosUseCase
    {
        private readonly IRecursoTerapiaRepository _repository;
        private readonly IMapper _mapper;

        public GetAllRecursosUseCase(IRecursoTerapiaRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RecursoTerapiaDto>> ExecuteAsync(string tipo = null)
        {
            IEnumerable<RecursoTerapia> recursos;

            if (!string.IsNullOrEmpty(tipo) && int.TryParse(tipo, out var tipoId))
            {
                recursos = await _repository.GetByTipoAsync(tipoId);
            }
            else
            {
                recursos = await _repository.GetAllAsync();
            }

            return _mapper.Map<IEnumerable<RecursoTerapiaDto>>(recursos);
        }
    }
}
