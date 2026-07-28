using AutoMapper;
using FisioTrackWeb.Application.DTOs.Recursos;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Recursos
{
    public class UpdateRecursoTerapiaUseCase : IUpdateRecursoTerapiaUseCase
    {
        private readonly IRecursoTerapiaRepository _repository;
        private readonly IMapper _mapper;

        public UpdateRecursoTerapiaUseCase(IRecursoTerapiaRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<RecursoTerapiaDto> ExecuteAsync(int id, CreateRecursoTerapiaDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
            {
                throw new Exception($"Recurso with id {id} not found");
            }

            // Update fields
            existing.Nombre = dto.NombreRecurso;
            existing.Descripcion = dto.Descripcion;
            existing.Tipo = dto.Tipo.ToUpper() == "CONSUMIBLE" ? 1 : (dto.Tipo.ToUpper() == "EQUIPO" ? 2 : 1);
            existing.imageUrl = dto.ImageUrl;
            
            // Only update CantidadTotal if provided
            if (dto.CantidadTotal > 0)
            {
                existing.CantidadTotal = dto.CantidadTotal;
            }

            await _repository.UpdateAsync(existing);
            return _mapper.Map<RecursoTerapiaDto>(existing);
        }
    }
}
