using AutoMapper;
using FisioTrackWeb.Application.DTOs.Recursos;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Recursos
{
    public class CreateRecursoTerapiaUseCase : ICreateRecursoTerapiaUseCase
    {
        private readonly IRecursoTerapiaRepository _repository;
        private readonly IMapper _mapper;

        public CreateRecursoTerapiaUseCase(IRecursoTerapiaRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<RecursoTerapiaDto> ExecuteAsync(CreateRecursoTerapiaDto dto)
        {
            // Convertir tipo string a entero
            // 1=CONSUMIBLE, 2=EQUIPO, 3=CAMILLA, 4=MAQUINA, 5=MOBILIARIO, 6=INSTRUMENTO, 7=OTRO
            int tipoId = dto.Tipo.ToUpper() switch
            {
                "CONSUMIBLE" => 1,
                "EQUIPO" => 2,
                "CAMILLA" => 3,
                "MAQUINA" => 4,
                "MOBILIARIO" => 5,
                "INSTRUMENTO" => 6,
                "OTRO" => 7,
                _ => 7 // Por defecto OTRO
            };

            var recurso = new RecursoTerapia
            {
                Nombre = dto.NombreRecurso,
                Descripcion = dto.Descripcion,
                CantidadTotal = dto.CantidadTotal,
                CantidadDisponible = dto.CantidadTotal, // Inicia igual al total
                Tipo = tipoId,
                imageUrl = dto.ImageUrl
            };
            
            var created = await _repository.AddAsync(recurso);
            return _mapper.Map<RecursoTerapiaDto>(created);
        }
    }
}
