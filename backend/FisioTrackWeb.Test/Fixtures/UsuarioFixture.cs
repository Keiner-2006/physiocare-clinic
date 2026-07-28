using FisioTrackWeb.Application.DTOs.Auth;
using FisioTrackWeb.Application.DTOs.Usuarios;
using FisioTrackWeb.Application.UseCases.Usuarios;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class UsuarioFixture
    {
        // Entidades
        public static Usuario CreateUsuario(
            int id = 1, 
            string email = "test@fisiotrack.com",
            string hashContraseña = "hashed_password",
            int rolId = 1,
            int personaId = 1,
            bool activo = true)
        {
            return new Usuario
            {
                Id = id,
                Email = email,
                HashsContraseña = hashContraseña,
                RolId = rolId,
                PersonaId = personaId,
                Activo = activo
            };
        }

        public static IEnumerable<Usuario> CreateMultipleUsuarios()
        {
            return new List<Usuario>
            {
                new Usuario { Id = 1, Email = "admin@fisiotrack.com", HashsContraseña = "hash1", RolId = 1, PersonaId = 1, Activo = true },
                new Usuario { Id = 2, Email = "doctor@fisiotrack.com", HashsContraseña = "hash2", RolId = 2, PersonaId = 2, Activo = true },
                new Usuario { Id = 3, Email = "recep@fisiotrack.com", HashsContraseña = "hash3", RolId = 3, PersonaId = 3, Activo = false }
            };
        }

        // DTOs
        public static UserDto CreateUserDto(
            int id = 1,
            string email = "test@fisiotrack.com",
            int rolId = 1,
            int personaId = 1,
            bool activo = true)
        {
            return new UserDto
            {
                Id = id,
                Email = email,
                RolId = rolId,
                PersonaId = personaId,
                Activo = activo
            };
        }

        public static IEnumerable<UserDto> CreateMultipleUserDtos()
        {
            return new List<UserDto>
            {
                new UserDto { Id = 1, Email = "admin@fisiotrack.com", RolId = 1, PersonaId = 1, Activo = true },
                new UserDto { Id = 2, Email = "doctor@fisiotrack.com", RolId = 2, PersonaId = 2, Activo = true },
                new UserDto { Id = 3, Email = "recep@fisiotrack.com", RolId = 3, PersonaId = 3, Activo = false }
            };
        }

        public static LoginRequestDto CreateLoginRequestDto(
            string email = "test@fisiotrack.com",
            string password = "password123")
        {
            return new LoginRequestDto
            {
                Email = email,
                Password = password
            };
        }

        public static LoginResponseDto CreateLoginResponseDto(
            string token = "jwt_token_here",
            int rolId = 1,
            int personaId = 1)
        {
            return new LoginResponseDto
            {
                Token = token,
                RolId = rolId,
                PersonaId = personaId
            };
        }

        public static CreateUsuarioDto CreateCreateUsuarioDto(
            string email = "test@fisiotrack.com",
            string contrasena = "password123",
            int rolId = 1,
            int personaId = 1)
        {
            return new CreateUsuarioDto
            {
                Email = email,
                Contrasena = contrasena,
                RolId = rolId,
                PersonaId = personaId
            };
        }

        // UserDto (del UseCase)
        public static UserDto CreateUsuarioDtoFromUseCase(
            int id = 1,
            string email = "test@fisiotrack.com",
            int rolId = 1,
            int personaId = 1,
            bool activo = true)
        {
            return new UserDto
            {
                Id = id,
                Email = email,
                RolId = rolId,
                PersonaId = personaId,
                Activo = activo
            };
        }
    }
}
