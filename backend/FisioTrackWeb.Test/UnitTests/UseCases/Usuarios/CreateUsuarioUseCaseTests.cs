using FisioTrackWeb.Application.DTOs.Usuarios;
using FisioTrackWeb.Application.UseCases.Usuarios;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Ports.IServices;
using FisioTrackWeb.Test.Fixtures;
using Moq;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Usuarios
{
    public class CreateUsuarioUseCaseTests
    {
        private readonly Mock<IUsuarioRepository> _mockUsuarioRepository;
        private readonly Mock<IPersonaRepository> _mockPersonaRepository;
        private readonly Mock<IEmailService> _mockEmailService;
        private readonly CreateUsuarioUseCase _useCase;

        public CreateUsuarioUseCaseTests()
        {
            _mockUsuarioRepository = new Mock<IUsuarioRepository>();
            _mockPersonaRepository = new Mock<IPersonaRepository>();
            _mockEmailService = new Mock<IEmailService>();
            _useCase = new CreateUsuarioUseCase(
                _mockUsuarioRepository.Object,
                _mockPersonaRepository.Object,
                _mockEmailService.Object);
        }

        private static Paciente CreateTestPaciente(int id = 1)
        {
            return new Paciente
            {
                Id = id,
                Primer_Nombre = "Juan",
                Segundo_Nombre = "",
                Primer_Apellido = "Pérez",
                Segundo_Apellido = "",
                Numero_Documento = "123456789",
                Telefono = "3000000000",
                CorreoElectronico = "juan@test.com",
                ContactoEmergencia = "emergencia",
                Direccion = "calle 123",
                FechaNacimiento = new DateTime(1990, 1, 1),
                GeneroId = 1,
                EstadoCivilId = 1,
                TipoDeSangreId = 1,
                TipoDocumentoId = 1
            };
        }

        [Fact]
        public async Task ExecuteAsync_WithValidData_CreatesUserSuccessfully()
        {
            var createDto = UsuarioFixture.CreateCreateUsuarioDto();
            var persona = CreateTestPaciente();

            _mockUsuarioRepository
                .Setup(r => r.GetByEmailAsync(createDto.Email))
                .ReturnsAsync((Usuario)null);
            _mockPersonaRepository
                .Setup(r => r.GetByIdAsync(createDto.PersonaId))
                .ReturnsAsync(persona);
            _mockUsuarioRepository
                .Setup(r => r.AddAsync(It.IsAny<Usuario>()))
                .ReturnsAsync((Usuario u) =>
                {
                    u.Id = 1;
                    return u;
                });

            var result = await _useCase.ExecuteAsync(createDto);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(createDto.Email, result.Email);
            Assert.Equal(createDto.RolId, result.RolId);
            Assert.Equal(createDto.PersonaId, result.PersonaId);
            Assert.True(result.Activo);
            _mockUsuarioRepository.Verify(r => r.GetByEmailAsync(createDto.Email), Times.Once);
            _mockUsuarioRepository.Verify(r => r.AddAsync(It.Is<Usuario>(u =>
                u.Email == createDto.Email &&
                u.RolId == createDto.RolId &&
                u.PersonaId == createDto.PersonaId &&
                u.Activo)), Times.Once);
            _mockEmailService.Verify(e => e.SendWelcomeEmail(
                createDto.Email,
                "Juan Pérez",
                createDto.Email,
                createDto.Contrasena), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithDuplicateEmail_ThrowsInvalidOperationException()
        {
            var createDto = UsuarioFixture.CreateCreateUsuarioDto();
            var existingUser = UsuarioFixture.CreateUsuario();

            _mockUsuarioRepository
                .Setup(r => r.GetByEmailAsync(createDto.Email))
                .ReturnsAsync(existingUser);

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _useCase.ExecuteAsync(createDto));

            Assert.Contains("ya existe", exception.Message.ToLower());
            _mockUsuarioRepository.Verify(r => r.GetByEmailAsync(createDto.Email), Times.Once);
            _mockUsuarioRepository.Verify(r => r.AddAsync(It.IsAny<Usuario>()), Times.Never);
            _mockEmailService.Verify(e => e.SendWelcomeEmail(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_WhenEmailServiceFails_StillCreatesUser()
        {
            var createDto = UsuarioFixture.CreateCreateUsuarioDto();
            var persona = CreateTestPaciente();

            _mockUsuarioRepository
                .Setup(r => r.GetByEmailAsync(createDto.Email))
                .ReturnsAsync((Usuario)null);
            _mockPersonaRepository
                .Setup(r => r.GetByIdAsync(createDto.PersonaId))
                .ReturnsAsync(persona);
            _mockUsuarioRepository
                .Setup(r => r.AddAsync(It.IsAny<Usuario>()))
                .ReturnsAsync((Usuario u) =>
                {
                    u.Id = 1;
                    return u;
                });
            _mockEmailService
                .Setup(e => e.SendWelcomeEmail(
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Throws(new InvalidOperationException("SMTP error"));

            var result = await _useCase.ExecuteAsync(createDto);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            _mockUsuarioRepository.Verify(r => r.AddAsync(It.IsAny<Usuario>()), Times.Once);
            _mockEmailService.Verify(e => e.SendWelcomeEmail(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithNonExistentPersona_CreatesUserWithDefaultName()
        {
            var createDto = UsuarioFixture.CreateCreateUsuarioDto();

            _mockUsuarioRepository
                .Setup(r => r.GetByEmailAsync(createDto.Email))
                .ReturnsAsync((Usuario)null);
            _mockPersonaRepository
                .Setup(r => r.GetByIdAsync(createDto.PersonaId))
                .ReturnsAsync((Persona)null);
            _mockUsuarioRepository
                .Setup(r => r.AddAsync(It.IsAny<Usuario>()))
                .ReturnsAsync((Usuario u) =>
                {
                    u.Id = 1;
                    return u;
                });

            var result = await _useCase.ExecuteAsync(createDto);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            _mockEmailService.Verify(e => e.SendWelcomeEmail(
                createDto.Email,
                "Usuario",
                createDto.Email,
                createDto.Contrasena), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_StoresHashedPassword()
        {
            var createDto = UsuarioFixture.CreateCreateUsuarioDto();

            _mockUsuarioRepository
                .Setup(r => r.GetByEmailAsync(createDto.Email))
                .ReturnsAsync((Usuario)null);
            _mockPersonaRepository
                .Setup(r => r.GetByIdAsync(createDto.PersonaId))
                .ReturnsAsync((Persona)null);
            _mockUsuarioRepository
                .Setup(r => r.AddAsync(It.IsAny<Usuario>()))
                .ReturnsAsync((Usuario u) =>
                {
                    u.Id = 1;
                    return u;
                });

            await _useCase.ExecuteAsync(createDto);

            _mockUsuarioRepository.Verify(r => r.AddAsync(It.Is<Usuario>(u =>
                !string.IsNullOrEmpty(u.HashsContraseña) &&
                u.HashsContraseña != createDto.Contrasena)), Times.Once);
        }
    }
}
