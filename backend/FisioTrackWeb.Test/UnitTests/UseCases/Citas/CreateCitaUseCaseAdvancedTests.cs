using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Application.UseCases.Citas;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using AutoMapper;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Citas
{
    /// <summary>
    /// Tests avanzados para CreateCitaUseCase
    /// Demuestra cómo testear validaciones y casos complejos
    /// </summary>
    public class CreateCitaUseCaseAdvancedTests
    {
        private readonly Mock<FisioTrackWeb.Domain.Ports.ICitaRepository> _mockCitaRepository;
        private readonly Mock<FisioTrackWeb.Domain.Ports.IPacienteRepository> _mockPacienteRepository;
        private readonly Mock<FisioTrackWeb.Domain.Ports.IFisioterapeutaRepository> _mockFisioterapeutaRepository;
        private readonly Mock<FisioTrackWeb.Domain.Ports.IServices.IEmailService> _mockEmailService;
        private readonly Mock<FisioTrackWeb.Domain.Ports.IServices.INotificationService> _mockNotificationService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly CreateCitaUseCase _useCase;

        public CreateCitaUseCaseAdvancedTests()
        {
            _mockCitaRepository = new Mock<FisioTrackWeb.Domain.Ports.ICitaRepository>();
            _mockPacienteRepository = new Mock<FisioTrackWeb.Domain.Ports.IPacienteRepository>();
            _mockFisioterapeutaRepository = new Mock<FisioTrackWeb.Domain.Ports.IFisioterapeutaRepository>();
            _mockEmailService = new Mock<FisioTrackWeb.Domain.Ports.IServices.IEmailService>();
            _mockNotificationService = new Mock<FisioTrackWeb.Domain.Ports.IServices.INotificationService>();
            _mockMapper = new Mock<IMapper>();
            
            _useCase = new CreateCitaUseCase(
                _mockCitaRepository.Object,
                _mockPacienteRepository.Object,
                _mockFisioterapeutaRepository.Object,
                _mockEmailService.Object,
                _mockNotificationService.Object,
                _mockMapper.Object
            );
        }

        [Fact]
        public async Task ExecuteAsync_WithValidData_CreatesCitaSuccessfully()
        {
            // ARRANGE
            var createDto = new CreateCitaDto
            {
                PacienteId = 1,
                FisioterapeutaId = 1,
                TipoCitaId = 1,
                FechaHoraInicio = DateTimeOffset.Now.AddDays(1),
                FechaHoraFin = DateTimeOffset.Now.AddDays(1).AddMinutes(45),
                EstadoCitaId = 1
            };

            var paciente = new FisioTrackWeb.Domain.Entities.Paciente
            {
                Id = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Pérez"
            };

            var fisioterapeuta = new FisioTrackWeb.Domain.Entities.Fisioterapeuta
            {
                Id = 1,
                Numero_Documento = "987654321",
                Primer_Nombre = "Dr. Carlos",
                Primer_Apellido = "López"
            };

            var citaEntity = CitaFixture.CreateValidCita();
            var citaDto = CitaFixture.CreateValidCitaDto();

            _mockPacienteRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(paciente);

            _mockFisioterapeutaRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(fisioterapeuta);

            _mockMapper
                .Setup(m => m.Map<FisioTrackWeb.Domain.Entities.Cita>(createDto))
                .Returns(citaEntity);

            _mockCitaRepository
                .Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Cita>()))
                .ReturnsAsync(citaEntity);

            _mockMapper
                .Setup(m => m.Map<CitaDto>(citaEntity))
                .Returns(citaDto);

            // ACT
            var result = await _useCase.ExecuteAsync(createDto);

            // ASSERT
            Assert.NotNull(result);
            Assert.Equal(citaDto.Id, result.Id);
            Assert.Equal(1, result.EstadoCitaId);

            // Verificar que se validó el paciente
            _mockPacienteRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
            
            // Verificar que se validó el fisioterapeuta
            _mockFisioterapeutaRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
            
            // Verificar que se creó la cita
            _mockCitaRepository.Verify(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Cita>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithInvalidPacienteId_ThrowsException()
        {
            // ARRANGE
            var createDto = new CreateCitaDto
            {
                PacienteId = 999, // Paciente no existe
                FisioterapeutaId = 1,
                TipoCitaId = 1,
                FechaHoraInicio = DateTimeOffset.Now.AddDays(1),
                FechaHoraFin = DateTimeOffset.Now.AddDays(1).AddMinutes(45),
                EstadoCitaId = 1
            };

            _mockPacienteRepository
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((FisioTrackWeb.Domain.Entities.Paciente)null);

            // ACT & ASSERT
            await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(createDto));

            // Verificar que no se intentó crear la cita
            _mockCitaRepository.Verify(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Cita>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_WithInvalidFisioterapeutaId_ThrowsException()
        {
            // ARRANGE
            var createDto = new CreateCitaDto
            {
                PacienteId = 1,
                FisioterapeutaId = 999, // Fisioterapeuta no existe
                TipoCitaId = 1,
                FechaHoraInicio = DateTimeOffset.Now.AddDays(1),
                FechaHoraFin = DateTimeOffset.Now.AddDays(1).AddMinutes(45),
                EstadoCitaId = 1
            };

            var paciente = new FisioTrackWeb.Domain.Entities.Paciente
            {
                Id = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Pérez"
            };

            _mockPacienteRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(paciente);

            _mockFisioterapeutaRepository
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((FisioTrackWeb.Domain.Entities.Fisioterapeuta)null);

            // ACT & ASSERT
            await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(createDto));

            // Verificar que no se intentó crear la cita
            _mockCitaRepository.Verify(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Cita>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_WithPastDateTime_ThrowsException()
        {
            // ARRANGE
            var createDto = new CreateCitaDto
            {
                PacienteId = 1,
                FisioterapeutaId = 1,
                TipoCitaId = 1,
                FechaHoraInicio = DateTimeOffset.Now.AddDays(-1), // Fecha pasada
                FechaHoraFin = DateTimeOffset.Now.AddDays(-1).AddMinutes(45),
                EstadoCitaId = 1
            };

            // ACT & ASSERT
            await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(createDto));

            // Verificar que no se intentó crear la cita
            _mockCitaRepository.Verify(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Cita>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_WithNullDto_ThrowsArgumentNullException()
        {
            // ACT & ASSERT
            await Assert.ThrowsAsync<ArgumentNullException>(() => _useCase.ExecuteAsync(null));
        }

        [Fact]
        public async Task ExecuteAsync_WithDuplicateCita_ThrowsException()
        {
            // ARRANGE
            var createDto = new CreateCitaDto
            {
                PacienteId = 1,
                FisioterapeutaId = 1,
                TipoCitaId = 1,
                FechaHoraInicio = DateTimeOffset.Now.AddDays(1),
                FechaHoraFin = DateTimeOffset.Now.AddDays(1).AddMinutes(45),
                EstadoCitaId = 1
            };

            var paciente = new FisioTrackWeb.Domain.Entities.Paciente
            {
                Id = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Pérez"
            };

            var fisioterapeuta = new FisioTrackWeb.Domain.Entities.Fisioterapeuta
            {
                Id = 1,
                Numero_Documento = "987654321",
                Primer_Nombre = "Dr. Carlos",
                Primer_Apellido = "López"
            };

            var citaEntity = CitaFixture.CreateValidCita();

            _mockPacienteRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(paciente);

            _mockFisioterapeutaRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(fisioterapeuta);

            _mockMapper
                .Setup(m => m.Map<FisioTrackWeb.Domain.Entities.Cita>(createDto))
                .Returns(citaEntity);

            _mockCitaRepository
                .Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Cita>()))
                .ThrowsAsync(new InvalidOperationException("Cita already exists at this time"));

            // ACT & ASSERT
            await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(createDto));
        }

        [Fact]
        public async Task ExecuteAsync_WhenEmailServiceFails_StillCreatesCita()
        {
            // ARRANGE
            var createDto = new CreateCitaDto
            {
                PacienteId = 1,
                FisioterapeutaId = 1,
                TipoCitaId = 1,
                FechaHoraInicio = DateTimeOffset.Now.AddDays(1),
                FechaHoraFin = DateTimeOffset.Now.AddDays(1).AddMinutes(45),
                EstadoCitaId = 1
            };

            var paciente = new FisioTrackWeb.Domain.Entities.Paciente
            {
                Id = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Pérez",
                CorreoElectronico = "juan@test.com"
            };

            var fisioterapeuta = new FisioTrackWeb.Domain.Entities.Fisioterapeuta
            {
                Id = 1,
                Numero_Documento = "987654321",
                Primer_Nombre = "Dr. Carlos",
                Primer_Apellido = "López",
                CorreoElectronico = "carlos@test.com"
            };

            var citaEntity = CitaFixture.CreateValidCita();
            var citaDto = CitaFixture.CreateValidCitaDto();

            _mockPacienteRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(paciente);
            _mockFisioterapeutaRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(fisioterapeuta);
            _mockMapper.Setup(m => m.Map<FisioTrackWeb.Domain.Entities.Cita>(createDto)).Returns(citaEntity);
            _mockCitaRepository.Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Cita>())).ReturnsAsync(citaEntity);
            _mockMapper.Setup(m => m.Map<CitaDto>(citaEntity)).Returns(citaDto);

            _mockEmailService
                .Setup(e => e.SendAppointmentEmail(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>()))
                .Throws(new Exception("SMTP error"));

            // ACT
            var result = await _useCase.ExecuteAsync(createDto);

            // ASSERT
            Assert.NotNull(result);
            _mockCitaRepository.Verify(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Cita>()), Times.Once);
            _mockEmailService.Verify(e => e.SendAppointmentEmail(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WhenNotificationServiceFails_StillCreatesCita()
        {
            // ARRANGE
            var createDto = new CreateCitaDto
            {
                PacienteId = 1,
                FisioterapeutaId = 1,
                TipoCitaId = 1,
                FechaHoraInicio = DateTimeOffset.Now.AddDays(1),
                FechaHoraFin = DateTimeOffset.Now.AddDays(1).AddMinutes(45),
                EstadoCitaId = 1
            };

            var paciente = new FisioTrackWeb.Domain.Entities.Paciente
            {
                Id = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Pérez",
                CorreoElectronico = "juan@test.com"
            };

            var fisioterapeuta = new FisioTrackWeb.Domain.Entities.Fisioterapeuta
            {
                Id = 1,
                Numero_Documento = "987654321",
                Primer_Nombre = "Dr. Carlos",
                Primer_Apellido = "López",
                CorreoElectronico = "carlos@test.com"
            };

            var citaEntity = CitaFixture.CreateValidCita();
            var citaDto = CitaFixture.CreateValidCitaDto();

            _mockPacienteRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(paciente);
            _mockFisioterapeutaRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(fisioterapeuta);
            _mockMapper.Setup(m => m.Map<FisioTrackWeb.Domain.Entities.Cita>(createDto)).Returns(citaEntity);
            _mockCitaRepository.Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Cita>())).ReturnsAsync(citaEntity);
            _mockMapper.Setup(m => m.Map<CitaDto>(citaEntity)).Returns(citaDto);

            _mockNotificationService
                .Setup(n => n.NotifyNewAppointmentAsync(It.IsAny<string>()))
                .ThrowsAsync(new Exception("Notification error"));

            // ACT
            var result = await _useCase.ExecuteAsync(createDto);

            // ASSERT
            Assert.NotNull(result);
            _mockCitaRepository.Verify(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Cita>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WhenPacienteHasNoEmail_SkipsEmailNotification()
        {
            // ARRANGE
            var createDto = new CreateCitaDto
            {
                PacienteId = 1,
                FisioterapeutaId = 1,
                TipoCitaId = 1,
                FechaHoraInicio = DateTimeOffset.Now.AddDays(1),
                FechaHoraFin = DateTimeOffset.Now.AddDays(1).AddMinutes(45),
                EstadoCitaId = 1
            };

            var paciente = new FisioTrackWeb.Domain.Entities.Paciente
            {
                Id = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Pérez",
                CorreoElectronico = null
            };

            var fisioterapeuta = new FisioTrackWeb.Domain.Entities.Fisioterapeuta
            {
                Id = 1,
                Numero_Documento = "987654321",
                Primer_Nombre = "Dr. Carlos",
                Primer_Apellido = "López",
                CorreoElectronico = null
            };

            var citaEntity = CitaFixture.CreateValidCita();
            var citaDto = CitaFixture.CreateValidCitaDto();

            _mockPacienteRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(paciente);
            _mockFisioterapeutaRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(fisioterapeuta);
            _mockMapper.Setup(m => m.Map<FisioTrackWeb.Domain.Entities.Cita>(createDto)).Returns(citaEntity);
            _mockCitaRepository.Setup(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Cita>())).ReturnsAsync(citaEntity);
            _mockMapper.Setup(m => m.Map<CitaDto>(citaEntity)).Returns(citaDto);

            // ACT
            var result = await _useCase.ExecuteAsync(createDto);

            // ASSERT
            Assert.NotNull(result);
            _mockEmailService.Verify(e => e.SendAppointmentEmail(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _mockCitaRepository.Verify(r => r.AddAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Cita>()), Times.Once);
        }
    }
}
