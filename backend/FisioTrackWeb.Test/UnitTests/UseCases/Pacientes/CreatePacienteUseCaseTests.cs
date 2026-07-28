using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Application.UseCases.Pacientes;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using AutoMapper;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Pacientes
{
    /// <summary>
    /// Tests para CreatePacienteUseCase
    /// Demuestra cómo testear un UseCase que crea entidades
    /// </summary>
    public class CreatePacienteUseCaseTests
    {
        private readonly Mock<FisioTrackWeb.Domain.Ports.IPacienteRepository> _mockRepository;
        private readonly Mock<FisioTrackWeb.Domain.Ports.IUsuarioRepository> _mockUsuarioRepository;
        private readonly Mock<FisioTrackWeb.Domain.Ports.IServices.IEmailService> _mockEmailService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly CreatePacienteUseCase _useCase;

        public CreatePacienteUseCaseTests()
        {
            _mockRepository = new Mock<FisioTrackWeb.Domain.Ports.IPacienteRepository>();
            _mockUsuarioRepository = new Mock<FisioTrackWeb.Domain.Ports.IUsuarioRepository>();
            _mockEmailService = new Mock<FisioTrackWeb.Domain.Ports.IServices.IEmailService>();
            _mockMapper = new Mock<IMapper>();
            _useCase = new CreatePacienteUseCase(
                _mockRepository.Object,
                _mockUsuarioRepository.Object,
                _mockEmailService.Object,
                _mockMapper.Object
            );
        }

        [Fact]
        public async Task ExecuteAsync_WithValidDto_CreatesPacienteSuccessfully()
        {
            // ARRANGE
            var createDto = PacienteFixture.CreateValidCreatePacienteDto();
            var pacienteEntity = PacienteFixture.CreateValidPaciente();
            var pacienteDto = PacienteFixture.CreateValidPacienteDto();

            _mockMapper
                .Setup(m => m.Map<FisioTrackWeb.Domain.Entities.Paciente>(createDto))
                .Returns(pacienteEntity);

            _mockRepository
                .Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Paciente>()))
                .ReturnsAsync(pacienteEntity);

            _mockMapper
                .Setup(m => m.Map<PacienteDto>(pacienteEntity))
                .Returns(pacienteDto);

            // ACT
            var result = await _useCase.ExecuteAsync(createDto);

            // ASSERT
            Assert.NotNull(result);
            Assert.Equal(pacienteDto.Id, result.Id);
            Assert.Equal(pacienteDto.Primer_Nombre, result.Primer_Nombre);

            _mockRepository.Verify(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Paciente>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WhenPrimerNombreIsNull_UsesDefaultPacienteInEmail()
        {
            var createDto = PacienteFixture.CreateValidCreatePacienteDto();
            createDto.Primer_Nombre = null;
            var pacienteEntity = PacienteFixture.CreateValidPaciente();
            var pacienteDto = PacienteFixture.CreateValidPacienteDto();

            _mockMapper.Setup(m => m.Map<FisioTrackWeb.Domain.Entities.Paciente>(createDto)).Returns(pacienteEntity);
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Paciente>())).ReturnsAsync(pacienteEntity);
            _mockMapper.Setup(m => m.Map<PacienteDto>(pacienteEntity)).Returns(pacienteDto);
            _mockUsuarioRepository.Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Usuario>())).ReturnsAsync(new FisioTrackWeb.Domain.Entities.Usuario { Id = 1 });

            var emailCalled = false;
            _mockEmailService.Setup(e => e.SendWelcomeEmail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string, string, string>((to, name, email, pwd) => { emailCalled = true; Assert.Equal("Paciente", name); });

            var result = await _useCase.ExecuteAsync(createDto);

            Assert.NotNull(result);
            Assert.True(emailCalled);
        }

        [Fact]
        public async Task ExecuteAsync_WithNullDto_ThrowsArgumentNullException()
        {
            // ARRANGE
            CreatePacienteDto nullDto = null;

            // ACT & ASSERT
            await Assert.ThrowsAsync<ArgumentNullException>(() => _useCase.ExecuteAsync(nullDto));
        }

        [Fact]
        public async Task ExecuteAsync_WithDuplicateDocumento_ThrowsException()
        {
            // ARRANGE
            var createDto = PacienteFixture.CreateValidCreatePacienteDto();
            var pacienteEntity = PacienteFixture.CreateValidPaciente();

            _mockMapper
                .Setup(m => m.Map<FisioTrackWeb.Domain.Entities.Paciente>(createDto))
                .Returns(pacienteEntity);

            _mockRepository
                .Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Paciente>()))
                .ThrowsAsync(new InvalidOperationException("Documento already exists"));

            // ACT & ASSERT
            await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(createDto));
        }

        [Fact]
        public async Task ExecuteAsync_WithoutEmail_SkipsEmailSending()
        {
            // ARRANGE
            var createDto = PacienteFixture.CreateValidCreatePacienteDto();
            createDto.CorreoElectronico = null;
            var pacienteEntity = PacienteFixture.CreateValidPaciente();
            var pacienteDto = PacienteFixture.CreateValidPacienteDto();

            _mockMapper.Setup(m => m.Map<FisioTrackWeb.Domain.Entities.Paciente>(createDto)).Returns(pacienteEntity);
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Paciente>())).ReturnsAsync(pacienteEntity);
            _mockMapper.Setup(m => m.Map<PacienteDto>(pacienteEntity)).Returns(pacienteDto);
            _mockUsuarioRepository.Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Usuario>())).ReturnsAsync(new FisioTrackWeb.Domain.Entities.Usuario { Id = 1 });

            // ACT
            var result = await _useCase.ExecuteAsync(createDto);

            // ASSERT
            Assert.NotNull(result);
            _mockEmailService.Verify(e => e.SendWelcomeEmail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_WhenEmailFails_StillCreatesPaciente()
        {
            // ARRANGE
            var createDto = PacienteFixture.CreateValidCreatePacienteDto();
            var pacienteEntity = PacienteFixture.CreateValidPaciente();
            var pacienteDto = PacienteFixture.CreateValidPacienteDto();

            _mockMapper.Setup(m => m.Map<FisioTrackWeb.Domain.Entities.Paciente>(createDto)).Returns(pacienteEntity);
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Paciente>())).ReturnsAsync(pacienteEntity);
            _mockMapper.Setup(m => m.Map<PacienteDto>(pacienteEntity)).Returns(pacienteDto);
            _mockUsuarioRepository.Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Usuario>())).ReturnsAsync(new FisioTrackWeb.Domain.Entities.Usuario { Id = 1 });

            _mockEmailService
                .Setup(e => e.SendWelcomeEmail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Throws(new Exception("SMTP error"));

            // ACT
            var result = await _useCase.ExecuteAsync(createDto);

            // ASSERT
            Assert.NotNull(result);
            _mockUsuarioRepository.Verify(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Usuario>()), Times.Once);
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Paciente>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_CreatesUserWithCorrectRole()
        {
            // ARRANGE
            var createDto = PacienteFixture.CreateValidCreatePacienteDto();
            var pacienteEntity = PacienteFixture.CreateValidPaciente();
            var pacienteDto = PacienteFixture.CreateValidPacienteDto();

            _mockMapper.Setup(m => m.Map<FisioTrackWeb.Domain.Entities.Paciente>(createDto)).Returns(pacienteEntity);
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Paciente>())).ReturnsAsync(pacienteEntity);
            _mockMapper.Setup(m => m.Map<PacienteDto>(pacienteEntity)).Returns(pacienteDto);
            _mockUsuarioRepository.Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Usuario>()))
                .ReturnsAsync((FisioTrackWeb.Domain.Entities.Usuario u) => { u.Id = 1; return u; });

            // ACT
            await _useCase.ExecuteAsync(createDto);

            // ASSERT - RolPacienteId = 2
            _mockUsuarioRepository.Verify(r => r.AddAsync(It.Is<FisioTrackWeb.Domain.Entities.Usuario>(u =>
                u.RolId == 2 && u.Activo)), Times.Once);
        }
    }
}
