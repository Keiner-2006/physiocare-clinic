using FisioTrackWeb.Application.DTOs.Auth;
using FisioTrackWeb.Application.DTOs.Usuarios;
using FisioTrackWeb.Test.Fixtures;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    /// <summary>
    /// Tests para los DTOs del módulo de Usuarios/Auth
    /// </summary>
    public class UsuarioDtoTests
    {
        #region UserDto Tests

        [Fact]
        public void UserDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = UsuarioFixture.CreateUserDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal("test@fisiotrack.com", dto.Email);
            Assert.Equal(1, dto.RolId);
            Assert.Equal(1, dto.PersonaId);
            Assert.True(dto.Activo);
        }

        [Fact]
        public void UserDto_WithDifferentData_SetsCorrectly()
        {
            // Arrange & Act
            var dto = UsuarioFixture.CreateUserDto(
                id: 5, 
                email: "otro@fisiotrack.com", 
                rolId: 2, 
                personaId: 3, 
                activo: false);

            // Assert
            Assert.Equal(5, dto.Id);
            Assert.Equal("otro@fisiotrack.com", dto.Email);
            Assert.Equal(2, dto.RolId);
            Assert.Equal(3, dto.PersonaId);
            Assert.False(dto.Activo);
        }

        [Fact]
        public void UserDto_DefaultValues_AreCorrect()
        {
            // Arrange & Act
            var dto = new UserDto();

            // Assert
            Assert.Equal(0, dto.Id);
            Assert.Equal(string.Empty, dto.Email);
            Assert.Equal(0, dto.RolId);
            Assert.Equal(0, dto.PersonaId);
            Assert.False(dto.Activo);
        }

        #endregion

        #region LoginRequestDto Tests

        [Fact]
        public void LoginRequestDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = UsuarioFixture.CreateLoginRequestDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal("test@fisiotrack.com", dto.Email);
            Assert.Equal("password123", dto.Password);
        }

        [Fact]
        public void LoginRequestDto_WithDifferentCredentials_SetsCorrectly()
        {
            // Arrange & Act
            var dto = UsuarioFixture.CreateLoginRequestDto(
                email: "otro@email.com", 
                password: "otracontraseña");

            // Assert
            Assert.Equal("otro@email.com", dto.Email);
            Assert.Equal("otracontraseña", dto.Password);
        }

        [Fact]
        public void LoginRequestDto_DefaultValues_AreEmpty()
        {
            // Arrange & Act
            var dto = new LoginRequestDto();

            // Assert
            Assert.Equal(string.Empty, dto.Email);
            Assert.Equal(string.Empty, dto.Password);
        }

        #endregion

        #region LoginResponseDto Tests

        [Fact]
        public void LoginResponseDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = UsuarioFixture.CreateLoginResponseDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal("jwt_token_here", dto.Token);
            Assert.Equal(1, dto.RolId);
            Assert.Equal(1, dto.PersonaId);
        }

        [Fact]
        public void LoginResponseDto_WithDifferentData_SetsCorrectly()
        {
            // Arrange & Act
            var dto = UsuarioFixture.CreateLoginResponseDto(
                token: "different_token", 
                rolId: 2, 
                personaId: 5);

            // Assert
            Assert.Equal("different_token", dto.Token);
            Assert.Equal(2, dto.RolId);
            Assert.Equal(5, dto.PersonaId);
        }

        [Fact]
        public void LoginResponseDto_DefaultValues_AreCorrect()
        {
            // Arrange & Act
            var dto = new LoginResponseDto();

            // Assert
            Assert.Equal(string.Empty, dto.Token);
            Assert.Equal(0, dto.RolId);
            Assert.Equal(0, dto.PersonaId);
        }

        #endregion

        #region CreateUsuarioDto Tests

        [Fact]
        public void CreateUsuarioDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = UsuarioFixture.CreateCreateUsuarioDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal("test@fisiotrack.com", dto.Email);
            Assert.Equal("password123", dto.Contrasena);
            Assert.Equal(1, dto.RolId);
            Assert.Equal(1, dto.PersonaId);
        }

        [Fact]
        public void CreateUsuarioDto_WithDifferentData_SetsCorrectly()
        {
            // Arrange & Act
            var dto = UsuarioFixture.CreateCreateUsuarioDto(
                email: "nuevo@fisiotrack.com", 
                contrasena: "nuevapass", 
                rolId: 3, 
                personaId: 10);

            // Assert
            Assert.Equal("nuevo@fisiotrack.com", dto.Email);
            Assert.Equal("nuevapass", dto.Contrasena);
            Assert.Equal(3, dto.RolId);
            Assert.Equal(10, dto.PersonaId);
        }

        [Fact]
        public void CreateUsuarioDto_DefaultValues_AreNullOrZero()
        {
            // Arrange & Act
            var dto = new CreateUsuarioDto();

            // Assert
            Assert.Null(dto.Email);
            Assert.Null(dto.Contrasena);
            Assert.Equal(0, dto.RolId);
            Assert.Equal(0, dto.PersonaId);
        }

        #endregion

        #region Collection Tests

        [Fact]
        public void MultipleUserDtos_CreatedSuccessfully()
        {
            // Arrange & Act
            var dtos = UsuarioFixture.CreateMultipleUserDtos();

            // Assert
            Assert.NotNull(dtos);
            Assert.Equal(3, dtos.Count());
        }

        [Fact]
        public void MultipleUserDtos_HaveCorrectData()
        {
            // Arrange
            var dtos = UsuarioFixture.CreateMultipleUserDtos().ToList();

            // Assert
            Assert.Equal("admin@fisiotrack.com", dtos[0].Email);
            Assert.Equal("doctor@fisiotrack.com", dtos[1].Email);
            Assert.Equal("recep@fisiotrack.com", dtos[2].Email);
            Assert.True(dtos[0].Activo);
            Assert.False(dtos[2].Activo);
        }

        #endregion
    }
}
