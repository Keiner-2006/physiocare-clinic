using AutoMapper;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Ports.IServices;

namespace FisioTrackWeb.Application.UseCases.Pacientes
{
    /// <summary>
    /// Crea un paciente y automáticamente genera un usuario con rol Paciente (RolId=3).
    /// La contraseña inicial es el número de documento del paciente.
    /// </summary>
    public class CreatePacienteUseCase : ICreatePacienteUseCase
    {
        private readonly IPacienteRepository _pacienteRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;

        // RolId=2 corresponde al rol "Paciente" en la base de datos
        private const int RolPacienteId = 2;

        public CreatePacienteUseCase(
            IPacienteRepository pacienteRepository,
            IUsuarioRepository usuarioRepository,
            IEmailService emailService,
            IMapper mapper)
        {
            _pacienteRepository = pacienteRepository;
            _usuarioRepository = usuarioRepository;
            _emailService = emailService;
            _mapper = mapper;
        }

        public async Task<PacienteDto> ExecuteAsync(CreatePacienteDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var paciente = _mapper.Map<Paciente>(dto);
            var created = await _pacienteRepository.AddAsync(paciente);

            // Crear usuario automáticamente para el paciente
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Numero_Documento);
            var usuario = new Usuario
            {
                Email = dto.CorreoElectronico,
                HashsContraseña = passwordHash,
                RolId = RolPacienteId,
                PersonaId = created.Id,
                Activo = true
            };
            await _usuarioRepository.AddAsync(usuario);

            // Enviar email de bienvenida con credenciales
            try
            {
                if (!string.IsNullOrWhiteSpace(dto.CorreoElectronico))
                {
                    _emailService.SendWelcomeEmail(
                        dto.CorreoElectronico,
                        dto.Primer_Nombre ?? "Paciente",
                        dto.CorreoElectronico,
                        dto.Numero_Documento);  // La contraseña inicial es el número de documento
                }
            }
            catch
            {
                // No bloquear creación por fallo de email
            }

            return _mapper.Map<PacienteDto>(created);
        }
    }

    public class UpdatePacienteUseCase : IUpdatePacienteUseCase
    {
        private readonly IPacienteRepository _pacienteRepository;
        private readonly IMapper _mapper;

        public UpdatePacienteUseCase(IPacienteRepository pacienteRepository, IMapper mapper)
        {
            _pacienteRepository = pacienteRepository;
            _mapper = mapper;
        }

        public async Task<PacienteDto> ExecuteAsync(UpdatePacienteDto dto)
        {
            var existing = await _pacienteRepository.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException("Paciente no encontrado");

            _mapper.Map(dto, existing);
            await _pacienteRepository.UpdateAsync(existing);
            return _mapper.Map<PacienteDto>(existing);
        }
    }

    public class GetPacienteByIdUseCase : IGetPacienteByIdUseCase
    {
        private readonly IPacienteRepository _pacienteRepository;
        private readonly IMapper _mapper;

        public GetPacienteByIdUseCase(IPacienteRepository pacienteRepository, IMapper mapper)
        {
            _pacienteRepository = pacienteRepository;
            _mapper = mapper;
        }

        public async Task<PacienteDto?> ExecuteAsync(int id)
        {
            var paciente = await _pacienteRepository.GetByIdWithDetailsAsync(id);
            return _mapper.Map<PacienteDto>(paciente);
        }
    }
}
