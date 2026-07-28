using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.PlanesTratamiento
{
    public class CreateTipoTerapiaUseCase : ICreateTipoTerapiaUseCase
    {
        private readonly ITiposTerapiaRepository _tiposTerapiaRepository;
        private readonly IMapper _mapper;

        public CreateTipoTerapiaUseCase(ITiposTerapiaRepository tiposTerapiaRepository, IMapper mapper)
        {
            _tiposTerapiaRepository = tiposTerapiaRepository;
            _mapper = mapper;
        }

        public async Task<TipoTerapiaDto> ExecuteAsync(CreateTipoTerapiaDto dto)
        {
            var tipoTerapia = _mapper.Map<TiposTerapia>(dto);
            var created = await _tiposTerapiaRepository.AddAsync(tipoTerapia);
            return _mapper.Map<TipoTerapiaDto>(created);
        }
    }

    public class UpdateTipoTerapiaUseCase : IUpdateTipoTerapiaUseCase
    {
        private readonly ITiposTerapiaRepository _tiposTerapiaRepository;
        private readonly IMapper _mapper;

        public UpdateTipoTerapiaUseCase(ITiposTerapiaRepository tiposTerapiaRepository, IMapper mapper)
        {
            _tiposTerapiaRepository = tiposTerapiaRepository;
            _mapper = mapper;
        }

        public async Task<TipoTerapiaDto> ExecuteAsync(UpdateTipoTerapiaDto dto)
        {
            var existing = await _tiposTerapiaRepository.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException("Tipo de Terapia no encontrado");

            _mapper.Map(dto, existing);
            await _tiposTerapiaRepository.UpdateAsync(existing);
            return _mapper.Map<TipoTerapiaDto>(existing);
        }
    }
}
