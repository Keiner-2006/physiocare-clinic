using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using FisioTrackWeb.Application.DTOs.Recepcionistas;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Recepcionistas
{
    public class CreateRecepcionistaUseCase : ICreateRecepcionistaUseCase
    {
        private readonly IRecepcionistaRepository _recepcionistaRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IMapper _mapper;

        public CreateRecepcionistaUseCase(
            IRecepcionistaRepository recepcionistaRepository,
            IUsuarioRepository usuarioRepository,
            IMapper mapper)
        {
            _recepcionistaRepository = recepcionistaRepository;
            _usuarioRepository = usuarioRepository;
            _mapper = mapper;
        }

        public async Task<RecepcionistaDto> ExecuteAsync(CreateRecepcionistaDto dto)
        {
            var recepcionista = _mapper.Map<Recepcionista>(dto);
            var created = await _recepcionistaRepository.AddAsync(recepcionista);

            // Crear usuario automáticamente para la recepcionista usando el número de documento como contraseña inicial
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Numero_Documento);
            var usuario = new Usuario
            {
                Email = dto.CorreoElectronico,
                HashsContraseña = passwordHash,
                RolId = dto.RolId, // Puede provenir del DTO o forzarse a 4
                PersonaId = created.Id,
                Activo = true
            };
            await _usuarioRepository.AddAsync(usuario);

            return _mapper.Map<RecepcionistaDto>(created);
        }
    }

    public class UpdateRecepcionistaUseCase : IUpdateRecepcionistaUseCase
    {
        private readonly IRecepcionistaRepository _recepcionistaRepository;
        private readonly IMapper _mapper;

        public UpdateRecepcionistaUseCase(IRecepcionistaRepository recepcionistaRepository, IMapper mapper)
        {
            _recepcionistaRepository = recepcionistaRepository;
            _mapper = mapper;
        }

        public async Task<RecepcionistaDto> ExecuteAsync(UpdateRecepcionistaDto dto)
        {
            var existing = await _recepcionistaRepository.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException("Recepcionista no encontrada");

            _mapper.Map(dto, existing);
            await _recepcionistaRepository.UpdateAsync(existing);
            return _mapper.Map<RecepcionistaDto>(existing);
        }
    }

    public class GetAllRecepcionistasUseCase : IGetAllRecepcionistasUseCase
    {
        private readonly IRecepcionistaRepository _recepcionistaRepository;
        private readonly IMapper _mapper;

        public GetAllRecepcionistasUseCase(IRecepcionistaRepository recepcionistaRepository, IMapper mapper)
        {
            _recepcionistaRepository = recepcionistaRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RecepcionistaDto>> ExecuteAsync()
        {
            var recepcionistas = await _recepcionistaRepository.GetAllWithDetailsAsync();
            return _mapper.Map<IEnumerable<RecepcionistaDto>>(recepcionistas);
        }
    }
}
