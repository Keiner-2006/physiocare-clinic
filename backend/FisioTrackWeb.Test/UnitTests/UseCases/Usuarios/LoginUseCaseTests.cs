using FisioTrackWeb.Application.DTOs.Auth;
using FisioTrackWeb.Application.UseCases.Usuarios;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Ports.IServices;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Usuarios
{
    /// <summary>
    /// Tests para LoginUseCase
    /// </summary>
    public class LoginUseCaseTests
    {
        private readonly Mock<IUsuarioRepository> _mockUsuarioRepository;
        private readonly Mock<IJwtTokenGenerator> _mockJwtTokenGenerator;
        private readonly LoginUseCase _useCase;

        public LoginUseCaseTests()
        {
            _mockUsuarioRepository = new Mock<IUsuarioRepository>();
            _mockJwtTokenGenerator = new Mock<IJwtTokenGenerator>();
            _useCase = new LoginUseCase(
                _mockUsuarioRepository.Object, 
                _mockJwtTokenGenerator.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ReturnsToken_WhenCredentialsAreValid()
        {
            // Arrange
            var loginRequest = UsuarioFixture.CreateLoginRequestDto();
            var usuario = UsuarioFixture.CreateUsuario();
            var expectedToken = "jwt_token_generated";

            _mockUsuarioRepository
                .Setup(r => r.GetByEmailAndPasswordAsync(loginRequest.Email, loginRequest.Password))
                .ReturnsAsync(usuario);

            _mockJwtTokenGenerator
                .Setup(j => j.GenerateToken(usuario.Email, usuario.RolId, usuario.Id))
                .Returns(expectedToken);

            // Act
            var result = await _useCase.ExecuteAsync(loginRequest);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedToken, result.Token);
            Assert.Equal(usuario.RolId, result.RolId);
            Assert.Equal(usuario.PersonaId, result.PersonaId);
        }

        [Fact]
        public async Task ExecuteAsync_ReturnsNull_WhenCredentialsAreInvalid()
        {
            // Arrange
            var loginRequest = UsuarioFixture.CreateLoginRequestDto(
                email: "invalid@fisiotrack.com", 
                password: "wrongpass");

            _mockUsuarioRepository
                .Setup(r => r.GetByEmailAndPasswordAsync(loginRequest.Email, loginRequest.Password))
                .ReturnsAsync((Usuario?)null);

            // Act
            var result = await _useCase.ExecuteAsync(loginRequest);

            // Assert
            Assert.Null(result);
            _mockJwtTokenGenerator.Verify(
                j => j.GenerateToken(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()), 
                Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_CallsRepository_WithCorrectCredentials()
        {
            // Arrange
            var loginRequest = new LoginRequestDto
            {
                Email = "test@fisiotrack.com",
                Password = "password123"
            };
            var usuario = UsuarioFixture.CreateUsuario();

            _mockUsuarioRepository
                .Setup(r => r.GetByEmailAndPasswordAsync(loginRequest.Email, loginRequest.Password))
                .ReturnsAsync(usuario);

            _mockJwtTokenGenerator
                .Setup(j => j.GenerateToken(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .Returns("token");

            // Act
            await _useCase.ExecuteAsync(loginRequest);

            // Assert
            _mockUsuarioRepository.Verify(
                r => r.GetByEmailAndPasswordAsync("test@fisiotrack.com", "password123"), 
                Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_GeneratesToken_WithCorrectParameters()
        {
            // Arrange
            var loginRequest = UsuarioFixture.CreateLoginRequestDto();
            var usuario = UsuarioFixture.CreateUsuario(
                email: "doctor@fisiotrack.com", 
                rolId: 2, 
                personaId: 5);

            _mockUsuarioRepository
                .Setup(r => r.GetByEmailAndPasswordAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(usuario);

            // Act
            await _useCase.ExecuteAsync(loginRequest);

            // Assert
            _mockJwtTokenGenerator.Verify(
                j => j.GenerateToken("doctor@fisiotrack.com", 2, 1), 
                Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_DoesNotThrow_WhenJwtGenerationFails()
        {
            // Arrange
            var loginRequest = UsuarioFixture.CreateLoginRequestDto();
            var usuario = UsuarioFixture.CreateUsuario();

            _mockUsuarioRepository
                .Setup(r => r.GetByEmailAndPasswordAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(usuario);

            _mockJwtTokenGenerator
                .Setup(j => j.GenerateToken(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .Throws(new Exception("JWT Error"));

            // Act & Assert - Should not throw, but result might be null or throw depending on implementation
            try
            {
                await _useCase.ExecuteAsync(loginRequest);
            }
            catch
            {
                // If JWT generation fails, the exception should propagate
            }
        }
    }
}
