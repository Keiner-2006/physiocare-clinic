using AutoMapper;
using FisioTrackWeb.Application.DTOs.TiposCita;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.TiposCita
{
    public class GetAllTiposCitaUseCase : IGetAllTiposCitaUseCase
    {
        private readonly ITipoCitaRepository _tipoCitaRepository;
        private readonly IMapper _mapper;

        public GetAllTiposCitaUseCase(ITipoCitaRepository tipoCitaRepository, IMapper mapper)
        {
            _tipoCitaRepository = tipoCitaRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TipoCitaDto>> ExecuteAsync()
        {
            var tiposCita = await _tipoCitaRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<TipoCitaDto>>(tiposCita);
        }
    }

    public class GetTipoCitaByIdUseCase : IGetTipoCitaByIdUseCase
    {
        private readonly ITipoCitaRepository _tipoCitaRepository;
        private readonly IMapper _mapper;

        public GetTipoCitaByIdUseCase(ITipoCitaRepository tipoCitaRepository, IMapper mapper)
        {
            _tipoCitaRepository = tipoCitaRepository;
            _mapper = mapper;
        }

        public async Task<TipoCitaDto?> ExecuteAsync(int id)
        {
            var tipoCita = await _tipoCitaRepository.GetByIdAsync(id);
            return tipoCita != null ? _mapper.Map<TipoCitaDto>(tipoCita) : null;
        }
    }

    public class CreateTipoCitaUseCase : ICreateTipoCitaUseCase
    {
        private readonly ITipoCitaRepository _tipoCitaRepository;
        private readonly IMapper _mapper;

        public CreateTipoCitaUseCase(ITipoCitaRepository tipoCitaRepository, IMapper mapper)
        {
            _tipoCitaRepository = tipoCitaRepository;
            _mapper = mapper;
        }

        public async Task<TipoCitaDto> ExecuteAsync(CreateTipoCitaDto createDto)
        {
            var tipoCita = _mapper.Map<Domain.Entities.TipoCita>(createDto);
            var created = await _tipoCitaRepository.AddAsync(tipoCita);
            return _mapper.Map<TipoCitaDto>(created);
        }
    }

    public class UpdateTipoCitaUseCase : IUpdateTipoCitaUseCase
    {
        private readonly ITipoCitaRepository _tipoCitaRepository;
        private readonly IMapper _mapper;

        public UpdateTipoCitaUseCase(ITipoCitaRepository tipoCitaRepository, IMapper mapper)
        {
            _tipoCitaRepository = tipoCitaRepository;
            _mapper = mapper;
        }

        public async Task<TipoCitaDto?> ExecuteAsync(int id, CreateTipoCitaDto updateDto)
        {
            var tipoCita = await _tipoCitaRepository.GetByIdAsync(id);
            if (tipoCita == null) return null;

            _mapper.Map(updateDto, tipoCita);
            await _tipoCitaRepository.UpdateAsync(tipoCita);
            return _mapper.Map<TipoCitaDto>(tipoCita);
        }
    }

    public class DeleteTipoCitaUseCase : IDeleteTipoCitaUseCase
    {
        private readonly ITipoCitaRepository _tipoCitaRepository;

        public DeleteTipoCitaUseCase(ITipoCitaRepository tipoCitaRepository)
        {
            _tipoCitaRepository = tipoCitaRepository;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            var tipoCita = await _tipoCitaRepository.GetByIdAsync(id);
            if (tipoCita == null) return false;

            // Soft delete - set es_activo to false
            tipoCita.EsActivo = false;
            await _tipoCitaRepository.UpdateAsync(tipoCita);
            return true;
        }
    }
}
