using FisioTrackWeb.Application.DTOs.Auth;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Ports.IServices;

namespace FisioTrackWeb.Application.UseCases.Usuarios
{
    public class LoginUseCase : ILoginUseCase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public LoginUseCase(IUsuarioRepository usuarioRepository, IJwtTokenGenerator jwtTokenGenerator)
        {
            _usuarioRepository = usuarioRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<LoginResponseDto?> ExecuteAsync(LoginRequestDto loginRequest)
        {
            var usuario = await _usuarioRepository.GetByEmailAndPasswordAsync(loginRequest.Email, loginRequest.Password);
            
            if (usuario == null)
            {
                return null;
            }

            var token = _jwtTokenGenerator.GenerateToken(usuario.Email, usuario.RolId, usuario.Id);

            return new LoginResponseDto
            {
                Token = token,
                RolId = usuario.RolId,
                PersonaId = usuario.PersonaId
            };
        }
    }
}
