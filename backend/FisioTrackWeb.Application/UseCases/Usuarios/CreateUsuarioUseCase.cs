using FisioTrackWeb.Application.DTOs.Usuarios;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Ports.IServices;

namespace FisioTrackWeb.Application.UseCases.Usuarios
{
    public class CreateUsuarioUseCase : ICreateUsuarioUseCase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPersonaRepository _personaRepository;
        private readonly IEmailService _emailService;

        public CreateUsuarioUseCase(
            IUsuarioRepository usuarioRepository,
            IPersonaRepository personaRepository,
            IEmailService emailService)
        {
            _usuarioRepository = usuarioRepository;
            _personaRepository = personaRepository;
            _emailService = emailService;
        }

        public async Task<UserDto> ExecuteAsync(CreateUsuarioDto dto)
        {
            // Verificar si el email ya existe
            var existingUser = await _usuarioRepository.GetByEmailAsync(dto.Email);
            if (existingUser != null)
            {
                throw new InvalidOperationException("Ya existe un usuario con este correo electrónico");
            }

            // Hash de la contraseña
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Contrasena);

            var usuario = new Usuario
            {
                Email = dto.Email,
                HashsContraseña = passwordHash,
                RolId = dto.RolId,
                PersonaId = dto.PersonaId,
                Activo = true
            };

            var created = await _usuarioRepository.AddAsync(usuario);

            // Enviar correo de bienvenida
            try
            {
                var persona = await _personaRepository.GetByIdAsync(dto.PersonaId);
                var nombrePersona = persona != null 
                    ? $"{persona.Primer_Nombre} {persona.Primer_Apellido}" 
                    : "Usuario";
                
                _emailService.SendWelcomeEmail(
                    dto.Email,
                    nombrePersona,
                    dto.Email,
                    dto.Contrasena
                );
            }
            catch (Exception ex)
            {
                // Log del error pero no fallar la creación del usuario
                Console.WriteLine($"Error al enviar correo de bienvenida: {ex.Message}");
            }

            return new UserDto
            {
                Id = created.Id,
                Email = created.Email,
                RolId = created.RolId,
                PersonaId = created.PersonaId,
                Activo = created.Activo
            };
        }
    }
}
